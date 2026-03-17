using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;//import this namespace.(to work with ado.net)

namespace InsertionExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                //create objects
                SqlConnection cn = new SqlConnection();
                SqlCommand cmd = new SqlCommand();

                //calling properties
                cn.ConnectionString = "data source=DESKTOP-S8CP3CH; integrated security=yes; initial catalog=departmentsandemployeesdatabase";
                cmd.CommandText = "insert into Employees values(25, 'hyderabad', 4500,1)";
                cmd.Connection = cn;

                //**Exceutescalar(),ExceuteReader(),ExecuteNonQuery() methods used only in connection oriented model only.
                //Open() and Close() methods are used in only connection oriented model.it opens the connection and close the connection will perform by these open() and close() methods. 
                //Disconnected oriented model SqlDataAdapter class  will take care of all Query excutions like(All crud opertions)
                //CRUD OPERTIONS MEANS(create,read(select command),update,delete) opertions.
                //Open() and Close() methods are NOT used in Disconnected  oriented model. 
                //ExecuteNonQuery() method used in connection oriented model only.it will exceute insert,update,delete  statements.ExecuteNonQuery() method not used in discponnected oriented model.
                //calling methods
                cn.Open();
                int result = cmd.ExecuteNonQuery();//connection model we used here.
                cn.Close();

                Console.WriteLine(result + " rows inserted");
            }

            catch (SqlException ex)//catch block will excute only if any error is occured while excuting the program.
            {
                Console.WriteLine("*********Message Error*****************");
                Console.WriteLine(ex.Message);
                Console.WriteLine("*********Stack  Error*****************");
                Console.WriteLine(ex.StackTrace);
                Console.WriteLine(Convert.ToString(ex.InnerException));
            }
            catch (Exception ex) //last catch block is alway Exception class.beacuse it is parent class for all the classes.
            {
                Console.WriteLine("*********Message Error*****************");
                Console.WriteLine(ex.Message);
                Console.WriteLine("*********Stack  Error*****************");
                Console.WriteLine(ex.StackTrace);
                Console.WriteLine(Convert.ToString(ex.InnerException));
            }
            Console.ReadKey();
        }
    }
    
}
