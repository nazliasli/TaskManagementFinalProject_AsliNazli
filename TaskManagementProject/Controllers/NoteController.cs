using Microsoft.AspNetCore.Mvc;
using TaskManagementProject.Data;
using TaskManagementProject.Models;
using System;
using System.IO;
using System.Linq;
using Microsoft.AspNetCore.Http;

namespace TaskManagementProject.Controllers
{
    public class NoteController : Controller
    {
        private readonly AppDbContext _context;

        public NoteController(AppDbContext context)
        {
            _context = context;
        }

        // notları listeleme 
        public IActionResult Index()
        {
            // Oturum açmış kullanıcının ID'sini alıyoruz
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                // Giriş yapmadıysa zorunlu olarak Login sayfasına fırlat
                return RedirectToAction("Login", "Account");
            }

            // Sadece bu kullanıcıya ait notları veritabanından çek
            var userNotes = _context.Notes
                .Where(n => n.UserId == userId.Value)
                .OrderByDescending(n => n.CreatedAt) // En yeni not en üstte dursun
                .ToList();

            return View(userNotes);
        }

        // yeni not olusturma
        [HttpPost]
        public IActionResult Create(Note note, IFormFile? noteImage)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            // Notun kime ait olduğunu arkada bağlıyoruz
            note.UserId = userId.Value;
            note.CreatedAt = DateTime.Now;

            // fotoğraf yükleme
            if (noteImage != null && noteImage.Length > 0)
            {
                // Dosyanın uzantısını alıyoruz (.jpg, .png vb.)
                var extension = Path.GetExtension(noteImage.FileName);

                // İsim çakışması olmasın diye benzersiz bir dosya adı üretiyoruz
                var newFileName = "note_" + Guid.NewGuid().ToString() + extension;

                // Projedeki fiziksel wwwroot/uploads klasörünün yolunu buluyoruz
                var uploadFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");

                // Eğer uploads klasörü yoksa otomatik oluşturuyoruz
                if (!Directory.Exists(uploadFolder))
                {
                    Directory.CreateDirectory(uploadFolder);
                }

                var filePath = Path.Combine(uploadFolder, newFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    noteImage.CopyTo(stream);
                }

                // Veritabanına kaydedilecek dosya adını modele atıyoruz
                note.ImagePath = newFileName;
            }

            if (!string.IsNullOrEmpty(note.Title) && !string.IsNullOrEmpty(note.Content))
            {
                _context.Notes.Add(note);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
        // Not düzenleme işlemi
        [HttpPost]
        public IActionResult Edit(Note note, IFormFile? editNoteImage)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            // Düzenlenmek istenen not gerçekten bu kullanıcıya mı ait kontrol eder
            var existingNote = _context.Notes.FirstOrDefault(n => n.Id == note.Id && n.UserId == userId.Value);
            if (existingNote != null)
            {
                existingNote.Title = note.Title;
                existingNote.Content = note.Content;

                // eğer yeni fotoğraf yüklenirse günceller
                if (editNoteImage != null && editNoteImage.Length > 0)
                {
                    var extension = Path.GetExtension(editNoteImage.FileName);
                    var newFileName = "note_" + Guid.NewGuid().ToString() + extension;
                    var uploadFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");

                    if (!Directory.Exists(uploadFolder)) Directory.CreateDirectory(uploadFolder);

                    var filePath = Path.Combine(uploadFolder, newFileName);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        editNoteImage.CopyTo(stream);
                    }

                    // Eski bir fotoğraf varsa sunucudan siler
                    if (!string.IsNullOrEmpty(existingNote.ImagePath))
                    {
                        var oldFilePath = Path.Combine(uploadFolder, existingNote.ImagePath);
                        if (System.IO.File.Exists(oldFilePath)) System.IO.File.Delete(oldFilePath);
                    }

                    existingNote.ImagePath = newFileName;
                }

                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
        // not silme işlemi
        public IActionResult Delete(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login", "Account");

            // Notu ve sahibini kontrol ederek bul
            var note = _context.Notes.FirstOrDefault(n => n.Id == id && n.UserId == userId.Value);
            if (note != null)
            {
                // Eğer nota ait fiziksel bir fotoğraf varsa sunucudan da siler
                if (!string.IsNullOrEmpty(note.ImagePath))
                {
                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", note.ImagePath);
                    if (System.IO.File.Exists(filePath))
                    {
                        System.IO.File.Delete(filePath);
                    }
                }

                _context.Notes.Remove(note);
                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}