using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OnDemandTest.Models;
using OnDemandTest.Resources;
using OnDemandTest.Services;

namespace OnDemandTest.Controllers;

[AllowAnonymous]
public class EmployeeController : Controller
{
    private readonly ILogger<EmployeeController> _logger;
    private readonly EmployeeService employeeService;

    public EmployeeController(ILogger<EmployeeController> logger, EmployeeService employeeService)
    {
        _logger = logger;
        this.employeeService = employeeService;
    }

    public IActionResult Index()
    {
        return View();
    }

    public IActionResult GetList()
    {
        List<EmployeeResource> list = employeeService.GetList();
        return Ok(list);
    }


    [HttpPost]
    public async Task<IActionResult> UploadExcel(IFormFile file)
    {
        if (file == null || file.Length == 0)
            return BadRequest("File tidak ditemukan");

        using var stream = new MemoryStream();
        await file.CopyToAsync(stream);

        var result = employeeService.UploadExcel(stream, file.FileName);
        return Ok(result);
    }

    [HttpPost]
    public IActionResult Delete(Guid id)
    {
        try
        {
            employeeService.Delete(id);
            return Json(new { response = "Employee deleted successfully" });
        }
        catch(Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
