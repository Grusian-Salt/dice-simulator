using Microsoft.AspNetCore.Mvc;
using DiceSimulator.Services;

namespace DiceSimulator.Controllers
{
    public class DiceController : Controller
    {
        private readonly DiceService _diceService;

        public DiceController(DiceService diceService)
        {
            _diceService = diceService;
        }

        public IActionResult Index()
        {
            ViewBag.RecentRolls = _diceService.GetHistory(5);
            return View();
        }
        
        public IActionResult Roll(int NumberOfDice)
        {
            if(NumberOfDice < 1 || NumberOfDice > 10)
            {
                TempData["Error"] = "Пожалуйста, выберите от 1 до 10 кубиков";
                return RedirectToAction("Index");
            }

            var result = _diceService.RollDice(NumberOfDice);
            return View("Result", result);
        }

        public IActionResult History()
        {
            var history = _diceService.GetHistory();
            return View(history);
        }

    }
}