using GymSystem.DAL.Models;
using GymSystem.DAL.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace MVCSession03.Controllers
{
    public class PlanController : Controller
    {
        // we will make 2 actions (index , Details)

        //private readonly GymDbContext dbContext = new GymDbContext();  // m4 hst5dm context fel controller tany .. bl referance mn al interface repo 

        // referance of interface repo 
        //private readonly IPlanRepository planRepository;
        //public PlanController()
        //{
        //    planRepository = new PlanRepository(); // hna ana lw 3ndy kza version ll plan (for test - for implemnt) .. a2dr a8ir al object bra7ty 7sb al 7ala aly ana feha .. 34an kda ast5dmt refreance interface gwah al class repos bto3ie ast5dm ay object mnhom
        //}

        #region Dependancy Injection 
        private readonly IGenericRepository<Plan> planRepository;
        public PlanController(IGenericRepository<Plan> _planRepository)
        {
            planRepository = _planRepository;
        }
        #endregion

        // first action  
        public async Task<IActionResult> Index(CancellationToken token)
        {
            var plan = await planRepository.GetAll(false, token); // token -> hygibo mn al browser .. fa 3mltha fel index() 34an ygily al request mn al browser 

            return View(plan);
        }

        // second Action 
        public async Task<IActionResult> Details(int id, CancellationToken token)
        {
            var plan = await planRepository.GetById(id, token); // token -> hygibo mn al browser .. fa 3mltha fel Details() 34an ygily al request mn al browser 

            if (plan == null)
                RedirectToAction(nameof(Index));

            return View(plan);
        }

    }
}
