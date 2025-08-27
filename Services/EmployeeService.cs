using OnDemandTest.Models;
using OnDemandTest.Repositories;
using OnDemandTest.Resources;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using NPOI.HSSF.UserModel;


namespace OnDemandTest.Services
{
    public class EmployeeService
    {
        private readonly DataContext db;
        public EmployeeService(DataContext db)
        {
            this.db = db;
        }

        public List<EmployeeResource> GetList()
        {
            try
            {
            var employees = db.Employee
                .Select(e => new EmployeeResource
                {
                    Id = e.Id,
                    NIK = e.NIK,
                    Name = e.Name,
                    Grade = e.Grade,
                    Department = e.Department,
                    Division = e.Division,
                    Salary = e.Salary
                })
                .OrderBy(e => e.NIK)
                .ToList();

            return employees;

            }catch(Exception ex)
            {
                throw new Exception("Failed get list employee", ex);
            }
        }

        public EmployeeResource GetByNIK(string NIK)
        {
            try
            {
                var employees = db.Employee
                   .Where(e => e.NIK == NIK)
                   .Select(e => new EmployeeResource
                   {
                       Id = e.Id,
                       NIK = e.NIK,
                       Name = e.Name,
                       Grade = e.Grade,
                       Department = e.Department,
                       Division = e.Division,
                       Salary = e.Salary
                   }).FirstOrDefault();

                return employees;

            }catch(Exception ex)
            {
                throw new Exception("Failed get employee data by nik", ex);
            }
        }
        public bool Delete(Guid Id)
        {
            try
            {
                var employee = db.Employee.FirstOrDefault(e => e.Id == Id);

                if (employee == null)
                {
                    throw new Exception($"Employee Id {Id} not found");
                }

                db.Employee.Remove(employee);
                db.SaveChanges();

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Failed delete employee", ex);
            }
        }


        public bool UploadExcel(Stream stream, string fileName)
        {
            try
            {

                IWorkbook workbook;
                stream.Position = 0;

                if (Path.GetExtension(fileName).ToLower() == ".xls")
                {
                    workbook = new HSSFWorkbook(stream);
                }
                else
                {
                    workbook = new XSSFWorkbook(stream);
                }

                var sheet = workbook.GetSheetAt(0);
                for (int row = 1; row <= sheet.LastRowNum - 1; row++)
                {
                    var currentRow = sheet.GetRow(row);
                    if (currentRow == null) continue;

                    var nik = currentRow.GetCell(0)?.ToString();

                    var existingEmployee = db.Employee.FirstOrDefault(e => e.NIK == nik);

                    if (existingEmployee != null)
                    {
                        existingEmployee.Name = currentRow.GetCell(1)?.ToString() ?? existingEmployee.Name;
                        existingEmployee.Grade = currentRow.GetCell(2)?.ToString() ?? existingEmployee.Grade;
                        existingEmployee.Department = currentRow.GetCell(3)?.ToString() ?? existingEmployee.Department;
                        existingEmployee.Division = currentRow.GetCell(4)?.ToString() ?? existingEmployee.Division;
                        existingEmployee.Salary = decimal.TryParse(currentRow.GetCell(5)?.ToString(), out var salary) ? salary : existingEmployee.Salary;
                        db.Employee.Update(existingEmployee);
                    }
                    else
                    {
                        var employee = new Employee
                        {
                            Id = Guid.NewGuid(),
                            NIK = nik ?? "Unknown",
                            Name = currentRow.GetCell(1)?.ToString() ?? "Unknown",
                            Grade = currentRow.GetCell(2)?.ToString() ?? "Unknown",
                            Department = currentRow.GetCell(3)?.ToString() ?? "Unknown",
                            Division = currentRow.GetCell(4)?.ToString() ?? "Unknown",
                            Salary = decimal.TryParse(currentRow.GetCell(5)?.ToString(), out var salary) ? salary : 0
                        };

                        db.Employee.Add(employee);
                    }
                }

                db.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Failed upload excel", ex);
            }
        }



    }
}
