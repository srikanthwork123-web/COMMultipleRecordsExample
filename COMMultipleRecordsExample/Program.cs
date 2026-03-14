using System;
using System.Data.SqlClient;//Import this namespace

namespace COMMultipleRecordsExample
{
    class Program
    {
        static void Main()
        {
            /* create reference variables */
            SqlConnection cn;
            SqlCommand cmd;
            SqlDataReader dr;

            /* create objects */
            
            cn = new SqlConnection();
            cmd = new SqlCommand();

            /* call properties */
            cn.ConnectionString = "data source=DESKTOP-13B42NJ; user id=sa; password=S@12345; initial catalog=company";
            cmd.CommandText = "select * from Employees";
            cmd.Connection = cn;
            /*
             *=>cn.Open();//Open() method is used to open the connection for sqlserver.
             *once open the connection then only you can execute the sql query. 
             *Without open the connection we can't execute the sqlquery.
             *(and it will throw the login failed error)
if you want to execute any sql query must and stood connection should be open

===================================================

=>Cn.close()=>close() method is used to close the connection for sqlserver.
once you get the result from sqlserver placing into variables (or) classes ,
after that we will close the connection.
*/
            /* call methods */
            cn.Open();
            dr = cmd.ExecuteReader();//if you want to read the table data we can go for exceutereader()
            while (dr.Read())//while loop is used to iterate/processing the List of data or collection of data.
            {//once ExecuteReader() method excute the query and get the data from database it will store in sqldatareader object/refrencevariablename.
             //Read() method will read the data from sqldatareader reference variablename.
                object obj1, obj2, obj3;
                //we can read the data 2 ways
                //1.sqldatareaderrefrencevaribale["databasecolumnname"];
                //2.sqldatareaderrefrencevaribale[Indexnumber];
                //this is the one way of reading the data based on columnname
                ////This is the firstway 
                //obj1 = dr["EmpID"];//sqldatareaderrefrencevaribale["databasecolumnname"];
                //obj2 = dr["EmpName"];
                //obj3 = dr["salary"];

//*************these 2 ways you can you any one of the way to read the data 
                //This is the Secondaway.based on index number based we can read the data.
                obj1 = dr[0];//sqldatareaderrefrencevaribale[Indexnumber];
                obj2 = dr[1];
                obj3 = dr[2];
                //int eid;
                //string ename;
                //decimal sal;

                int eid = Convert.ToInt32(obj1);
                string ename = Convert.ToString(obj2);
                decimal sal = Convert.ToDecimal(obj3);
                
                Console.WriteLine("EmpID: " + eid + "\nEmpName: " + ename + "\nSalary: " + sal + "\n");
            }
            cn.Close();

            Console.ReadKey();
        }
    }
}


