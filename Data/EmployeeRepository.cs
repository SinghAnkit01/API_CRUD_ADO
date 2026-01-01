using System.Data;
using System.Data.SqlClient;

public class EmployeeRepository
{
    private readonly string _conn;

    public EmployeeRepository(IConfiguration config)
    {
        _conn = config.GetConnectionString("DefaultConnection");
    }

    [Obsolete]
    public List<Employee> GetAll()
    {
        var list = new List<Employee>();

        using SqlConnection con = new(_conn);
        using SqlCommand cmd = new("sp_Employee_CRUD_WebAPI", con);

        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@Action", "SELECT");

        var msg = new SqlParameter("@Message", SqlDbType.NVarChar, 100)
        {
            Direction = ParameterDirection.Output
        };
        cmd.Parameters.Add(msg);

        con.Open();
        using SqlDataReader dr = cmd.ExecuteReader(); // this will be in case of select 
        while (dr.Read())
        {
            list.Add(new Employee
            {
                Id = (int)dr["Id"],
                Name = dr["Name"].ToString(),
                Email = dr["Email"].ToString(),
                Age = (int)dr["Age"]
            });
        }

        return list;
    }

    public string Insert(Employee emp)
    {
        return ExecuteNonQuery("INSERT", emp);
    }

    public string Update(Employee emp)
    {
        return ExecuteNonQuery("UPDATE", emp);
    }

    public string Delete(int id)
    {
        return ExecuteNonQuery("DELETE", new Employee { Id = id });
    }

    private string ExecuteNonQuery(string action, Employee emp)
    {
        using SqlConnection con = new(_conn);
        using SqlCommand cmd = new("sp_Employee_CRUD_WebAPI", con);

        cmd.CommandType = CommandType.StoredProcedure;
        cmd.Parameters.AddWithValue("@Action", action);
        cmd.Parameters.AddWithValue("@Id", emp.Id);
        cmd.Parameters.AddWithValue("@Name", emp.Name ?? (object)DBNull.Value);
        cmd.Parameters.AddWithValue("@Email", emp.Email ?? (object)DBNull.Value);
        cmd.Parameters.AddWithValue("@Age", emp.Age);

        var msg = new SqlParameter("@Message", SqlDbType.NVarChar, 100)
        {
            Direction = ParameterDirection.Output
        };
        cmd.Parameters.Add(msg);

        con.Open();
        cmd.ExecuteNonQuery(); // this will be in case of insert,update ,delete

        return msg.Value.ToString();
    }
}
