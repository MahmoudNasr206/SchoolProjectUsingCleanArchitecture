namespace SchoolProject.Core.Features.Departments.Queries.Results
{
    public class GetDepartmentPaginatedListResponse
    {
        public int DeptID { get; set; }
        public string? Name { get; set; }

        public GetDepartmentPaginatedListResponse(int deptId, string? name)
        {
            DeptID = deptId;
            Name = name;
        }
    }
}
