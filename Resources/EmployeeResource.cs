namespace OnDemandTest.Resources
{
    public class EmployeeResource
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string NIK { get; set; }
        // M1, S9, S8, S7, S6,
        public string Grade { get; set; }
        public string Department { get; set; }
        public string Division { get; set; }
        public decimal Salary { get; set; }
    }
}
