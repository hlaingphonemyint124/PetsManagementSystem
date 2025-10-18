using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using PetsMVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace PetsMVC.Controllers
{
    //[Route("[controller]")]

    //[Route("[controller]/{action=Index}/{Id=0}")]
    public class PetsController : Controller
    {
        private readonly PetsDbContext _context;

        private readonly IWebHostEnvironment environment;
        public PetsController(PetsDbContext petsDbContext, IWebHostEnvironment environment)
        {
            this._context = petsDbContext;
            this.environment = environment;
        }
        [HttpGet]

    
        public async Task<IActionResult> Index(int? page, int? pageSize)
        {
            int pageNumber = page ?? 1;
            int defaultPageSize = pageSize ?? 4; 
            int totalRecords = await _context.PetsTable.CountAsync();
            var petsList = await _context.PetsTable.OrderByDescending(x => x.Id).Skip((pageNumber - 1) * defaultPageSize).Take(defaultPageSize).ToListAsync();
            petsList = petsList.OrderByDescending(x=>x.Id).ToList();
            foreach (var pets in petsList) 
            {
                if (pets.PhotoFileName == ""|pets.PhotoFileName == null)
                {
                    pets.PhotoFileName = "NoData.jpg";
                }
            }
             var pagedPetsList = new PagedList<PetsViewModel>(petsList, pageNumber, defaultPageSize, totalRecords);

            return View(pagedPetsList);
        }
        
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(PetsViewModel addPetsViewModel, IFormFile PhotoFile){
            try
            {
                string? strPhotoFile = "NoData.jpg";
                if (PhotoFile != null){
                    string strDateTime = DateTime.Now.ToString("yyyyMMddHHmmss",
                    CultureInfo.InvariantCulture);
                    strPhotoFile = strDateTime+"_"+PhotoFile.FileName;
                    string? PhotoFullPath = environment.WebRootPath+"/images/"+
                    strPhotoFile;
                    using(var fileStream = new FileStream(PhotoFullPath,FileMode.Create))
                    {
                        await PhotoFile.CopyToAsync(fileStream);
                    }
                }
                PetsViewModel petsViewModel= new PetsViewModel() {
                    Id = addPetsViewModel.Id,
                    PetName = addPetsViewModel.PetName, 
                    Gender = addPetsViewModel.Gender,
                    DateOfBirth = addPetsViewModel.DateOfBirth,
                    PhotoFileName = strPhotoFile
                };
                await _context.AddAsync(petsViewModel);
                await _context.SaveChangesAsync();
                TempData["successMessage"] = $"New Pet was Created({addPetsViewModel.PetName})";
                return RedirectToAction(nameof(Index));                
            }
            catch (Exception ex)
            {
                TempData["error message"] = ex.Message + "<br/>" + ex.StackTrace;
                return View();
            }
        }
        
        [HttpGet] //Load Form with data
        public async Task<IActionResult> Edit(int id) {
            try {
                var pets = await _context.PetsTable.SingleOrDefaultAsync(p => p.Id == id);
                TempData["DateOfBirth"] = pets.DateOfBirth?.ToString();               
                TempData["PhotoFilePath"] = "/images/" + pets.PhotoFileName;
                if (pets.Gender != null) {
                    TempData["Gender"] = pets.Gender?.ToString();
                } else {
                    TempData["Gender"] = "Unknown";
                } 
                return View(pets);
            } catch (Exception ex) {
                TempData["errorMessage"] = ex.Message + "<br/>" + ex.StackTrace;
                return View();
            }
        }
        // GET:FriendController/Edit/
        [HttpPost]
        public async Task<IActionResult> Edit(PetsViewModel editpetsViewModel, IFormFile PhotoFile) {
            try {
                var pets = await _context.PetsTable.SingleOrDefaultAsync(p => p.Id == editpetsViewModel.Id);
                if (pets == null) {
                    TempData["errorMessage"] = $"Pet Not Found with Id {editpetsViewModel.Id}";
                    return View("No data");
                } else 
                {
                    pets.PetName = editpetsViewModel.PetName;
                    pets.Gender = editpetsViewModel.Gender;
                    pets.DateOfBirth = editpetsViewModel.DateOfBirth;
                    if (PhotoFile != null) {
                        string strDateTime = DateTime.Now.ToString("yyyyMMddHHmmss", CultureInfo.InvariantCulture);
                        string strPhotoFile = strDateTime + "_" + PhotoFile.FileName;
                        string PhotoFullPath = environment.WebRootPath + "/images/" + strPhotoFile;
                        using (var fileStream = new FileStream(PhotoFullPath, FileMode.Create)) {
                            await PhotoFile.CopyToAsync(fileStream);
                        }
                        pets.PhotoFileName = strPhotoFile;
                    } else {
                        pets.PhotoFileName = editpetsViewModel.PhotoFileName; 
                    }
                    await _context.SaveChangesAsync();
                    TempData["successMessage"] = $"Pet Record was Edited ({editpetsViewModel.PetName}).";
                    return RedirectToAction(nameof(Index));
                }}
                
            catch (Exception ex)
            {
                TempData["error message"] = ex.Message + "<br/>" + ex.StackTrace;
                return View();
            }
        }
                // GET:FriendController/Delete/4
        [HttpGet]
        public async Task<IActionResult> Delete(int id) {
            try {
                var pets = await _context.PetsTable.SingleOrDefaultAsync(p => p.Id == id);
                TempData["DateOfBirth"] = pets.DateOfBirth?.ToString();
                TempData["PhotoFilePath"] = "/images/" + pets.PhotoFileName;
                if (pets.Gender != null) {
                    TempData["Gender"] = pets.Gender?.ToString();
                } else {
                    TempData["Gender"] = "Unknown";
                }
                return View(pets);
            } catch (Exception ex) {
                TempData["errorMessage"] = ex.Message + "<br/>" + ex.StackTrace;
                return View();
            }
        }
        [HttpPost]
        public async Task<IActionResult> Delete(PetsViewModel deletepetsViewModel) {
            try {
                var pets = await _context.PetsTable.SingleOrDefaultAsync(p => p.Id == deletepetsViewModel.Id);
                if (pets == null) {
                    TempData["errorMessage"] = $"Pet Not Found with Id {deletepetsViewModel.Id}";
                    return View("");
                } else {
                    _context.PetsTable.Remove(pets);
                    await _context.SaveChangesAsync();
                    TempData["successMessage"] = $"Pet Record was Deleted ({deletepetsViewModel.PetName}).";
                    return RedirectToAction(nameof(Index));
                }}
            catch (Exception ex)
            {
                TempData["error message"] = ex.Message + "<br/>" + ex.StackTrace;
                return View();
            }
        }

        

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)] 
        public IActionResult Error()
        {
            return View("Error!");
        }   
    }
}