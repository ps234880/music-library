//using Application.Models;
//using Application.Services;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.AspNetCore.Mvc.RazorPages;

//namespace Presentation.Pages.Artists
//{
//    public class CreateModel : PageModel
//    {
//        private readonly ArtistService _artistService;

//        public CreateModel(ArtistService artistService)
//        {
//            _artistService = artistService;
//        }

//        [BindProperty]
//        public Artist Artist { get; set; } = new Artist();
//        // wanneer gebruik je wel of geen domeinmodel
//        // Todo: overposting id hoef niet, want dat doet de database. dedicated models. type modelen. requestmodels, commandmmodels
//        public async Task<IActionResult> OnPostAsync()
//        {
//            if (!ModelState.IsValid)
//            {
//                return Page();
//            }

//            await _artistService.AddAsync(Artist);

//            return RedirectToPage("./Index");
//        }
//    }
//}
