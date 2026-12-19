using Microsoft.Data.SqlClient;
using static System.Console;

OutputEncoding = System.Text.Encoding.UTF8;
SqlProgram pr = new SqlProgram();

while (true)
{
    WriteLine("1. Connect database");
    WriteLine("2. Disconnect database");
    WriteLine("3. Show all products");
    WriteLine("4. Show all categories");
    WriteLine("5. Show all suppliers");
    WriteLine("6. Show product with max quantity");
    WriteLine("7. Show product with min cost price");
    WriteLine("8. Show products by category");
    WriteLine("9. Show products by supplier");
    WriteLine("10. Show oldest product");
    WriteLine("11. Show average quantity by category");
    WriteLine("0. Exit");
    Write("Select option: ");
    string choice = ReadLine();
    WriteLine();
    switch (choice)
    {
        case "1":
            pr.ConnectDb();
            break;
        case "2":
            pr.DisconnectDb();
            break;
        case "3":
            pr.ShowAllProducts();
            break;
        case "4":
            pr.ShowAllTypes();
            break;
        case "5":
            pr.ShowAllSuppliers();
            break;
        case "6":
            pr.ShowMaxQuantity();
            break;
        case "7":
            pr.ShowMinCost();
            break;
        case "8":
            Write("Enter category name: ");
            string typeName = ReadLine();
            pr.ShowByType(typeName);
            break;
        case "9":
            Write("Enter supplier name: ");
            string supplierName = ReadLine();
            pr.ShowBySupplier(supplierName);
            break;
        case "10":
            pr.ShowOldestProduct();
            break;
        case "11":
            pr.ShowAvgQuantityByType();
            break;
        case "0":
            return;
        default:
            WriteLine("Invalid option.");
            WriteLine();
            break;
    }
}
class SqlProgram
{
    SqlConnection conn = null;
    SqlDataReader rdr = null;
    public SqlProgram()
    {
        conn = new SqlConnection();
        string ConStr = @"Data Source = (localdb)\MSSQLLocalDB; Initial Catalog = Warehouse; Integrated Security = SSPI;";
        conn.ConnectionString = ConStr;
    }
    public void ConnectDb()
    {
        try
        {
            conn.Open();
            WriteLine("Connect database");
        }
        catch (Exception ex)
        {
            WriteLine(ex.Message);
        }
    }
    public void DisconnectDb()
    {
        try
        {
            if (rdr != null) rdr.Close();
            if (conn != null) conn.Close();
            WriteLine("Disconnect database");
        }
        catch (Exception ex)
        {
            WriteLine(ex.Message);
        }
    }
    public void ShowAllProducts()
    {
        try
        {
            string TextCom = @"select * from Products";
            SqlCommand cmd = new SqlCommand(TextCom, conn);
            conn.Open();
            rdr = cmd.ExecuteReader();
            for (int i = 0; i < rdr.FieldCount; i++)
            {
                SetCursorPosition(i * 25, CursorTop);
                Write(rdr.GetName(i) + "\t");
            }
            WriteLine();
            while (rdr.Read())
            {
                for (int i = 0; i < rdr.FieldCount; i++)
                {
                    SetCursorPosition(i * 25, CursorTop);
                    Write(rdr[i].ToString() + "\t");
                }
                WriteLine();
            }
            WriteLine();
        }
        catch (Exception ex)
        {
            WriteLine(ex.Message);
        }
        finally
        {
            if (rdr != null) rdr.Close();
            if (conn != null) conn.Close();
        }
    }
    public void ShowAllTypes()
    {
        try
        {
            string TextCom = @"select * from Category";
            SqlCommand cmd = new SqlCommand(TextCom, conn);
            conn.Open();
            rdr = cmd.ExecuteReader();
            for (int i = 0; i < rdr.FieldCount; i++)
            {
                SetCursorPosition(i * 25, CursorTop);
                Write(rdr.GetName(i) + "\t");
            }
            WriteLine();
            while (rdr.Read())
            {
                for (int i = 0; i < rdr.FieldCount; i++)
                {
                    SetCursorPosition(i * 25, CursorTop);
                    Write(rdr[i].ToString() + "\t");
                }
                WriteLine();
            }
            WriteLine();
        }
        catch (Exception ex)
        {
            WriteLine(ex.Message);
        }
        finally
        {
            if (rdr != null) rdr.Close();
            if (conn != null) conn.Close();
        }
    }
    public void ShowAllSuppliers()
    {
        try
        {
            string TextCom = @"select * from Suppliers";
            SqlCommand cmd = new SqlCommand(TextCom, conn);
            conn.Open();
            rdr = cmd.ExecuteReader();
            for (int i = 0; i < rdr.FieldCount; i++)
            {
                SetCursorPosition(i * 25, CursorTop);
                Write(rdr.GetName(i) + "\t");
            }
            WriteLine();
            while (rdr.Read())
            {
                for (int i = 0; i < rdr.FieldCount; i++)
                {
                    SetCursorPosition(i * 25, CursorTop);
                    Write(rdr[i].ToString() + "\t");
                }
                WriteLine();
            }
            WriteLine();
        }
        catch (Exception ex)
        {
            WriteLine(ex.Message);
        }
        finally
        {
            if (rdr != null) rdr.Close();
            if (conn != null) conn.Close();
        }
    }
    public void ShowMaxQuantity()
    {
        try
        {
            string TextCom = @"select top 1 * from Products order by Quantity desc";
            SqlCommand cmd = new SqlCommand(TextCom, conn);
            conn.Open();
            rdr = cmd.ExecuteReader();
            for (int i = 0; i < rdr.FieldCount; i++)
            {
                SetCursorPosition(i * 25, CursorTop);
                Write(rdr.GetName(i) + "\t");
            }
            WriteLine();
            while (rdr.Read())
            {
                for (int i = 0; i < rdr.FieldCount; i++)
                {
                    SetCursorPosition(i * 25, CursorTop);
                    Write(rdr[i].ToString() + "\t");
                }
                WriteLine();
            }
            WriteLine();
        }
        catch (Exception ex)
        {
            WriteLine(ex.Message);
        }
        finally
        {
            if (rdr != null) rdr.Close();
            if (conn != null) conn.Close();
        }
    }
    public void ShowMinCost()
    {
        try
        {
            string TextCom = @"select top 1 * from Products order by CostPrice";
            SqlCommand cmd = new SqlCommand(TextCom, conn);
            conn.Open();
            rdr = cmd.ExecuteReader();
            for (int i = 0; i < rdr.FieldCount; i++)
            {
                SetCursorPosition(i * 25, CursorTop);
                Write(rdr.GetName(i) + "\t");
            }
            WriteLine();
            while (rdr.Read())
            {
                for (int i = 0; i < rdr.FieldCount; i++)
                {
                    SetCursorPosition(i * 25, CursorTop);
                    Write(rdr[i].ToString() + "\t");
                }
                WriteLine();
            }
            WriteLine();
        }
        catch (Exception ex)
        {
            WriteLine(ex.Message);
        }
        finally
        {
            if (rdr != null) rdr.Close();
            if (conn != null) conn.Close();
        }
    }
    public void ShowByType(string typeName)
    {
        try
        {
            string TextCom = @"select p.[Name] as ProductName, c.[Name] as CategoryName, p.Quantity, p.CostPrice
            from Products p 
            join Category c on p.CategoryId = c.Id
            where c.[Name] = @p1";
            SqlCommand cmd = new SqlCommand(TextCom, conn);
            cmd.Parameters.AddWithValue("@p1", typeName);
            conn.Open();
            rdr = cmd.ExecuteReader();
            for (int i = 0; i < rdr.FieldCount; i++)
            {
                SetCursorPosition(i * 25, CursorTop);
                Write(rdr.GetName(i) + "\t");
            }
            WriteLine();
            while (rdr.Read())
            {
                for (int i = 0; i < rdr.FieldCount; i++)
                {
                    SetCursorPosition(i * 25, CursorTop);
                    Write(rdr[i].ToString() + "\t");
                }
                WriteLine();
            }
            WriteLine();
        }
        catch (Exception ex)
        {
            WriteLine(ex.Message);
        }
        finally
        {
            if (rdr != null) rdr.Close();
            if (conn != null) conn.Close();
        }
    }
    public void ShowBySupplier(string supplierName)
    {
        try
        {
            string TextCom = @"select p.[Name] as ProductName, s.[Name] as SupplierName, p.Quantity, p.CostPrice
            from Products p
            join Suppliers s on p.SupplierId = s.Id
            where s.[Name] = @p1";
            SqlCommand cmd = new SqlCommand(TextCom, conn);
            cmd.Parameters.AddWithValue("@p1", supplierName);
            conn.Open();
            rdr = cmd.ExecuteReader();
            for (int i = 0; i < rdr.FieldCount; i++)
            {
                SetCursorPosition(i * 25, CursorTop);
                Write(rdr.GetName(i) + "\t");
            }
            WriteLine();
            while (rdr.Read())
            {
                for (int i = 0; i < rdr.FieldCount; i++)
                {
                    SetCursorPosition(i * 25, CursorTop);
                    Write(rdr[i].ToString() + "\t");
                }
                WriteLine();
            }
            WriteLine();
        }
        catch (Exception ex)
        {
            WriteLine(ex.Message);
        }
        finally
        {
            if (rdr != null) rdr.Close();
            if (conn != null) conn.Close();
        }
    }
    public void ShowOldestProduct()
    {
        try
        {
            string TextCom = @"select top 1 * FROM Products order by SupplyDate";
            SqlCommand cmd = new SqlCommand(TextCom, conn);
            conn.Open();
            rdr = cmd.ExecuteReader();
            for (int i = 0; i < rdr.FieldCount; i++)
            {
                SetCursorPosition(i * 25, CursorTop);
                Write(rdr.GetName(i) + "\t");
            }
            WriteLine();
            while (rdr.Read())
            {
                for (int i = 0; i < rdr.FieldCount; i++)
                {
                    SetCursorPosition(i * 25, CursorTop);
                    Write(rdr[i].ToString() + "\t");
                }
                WriteLine();
            }
            WriteLine();
        }
        catch (Exception ex)
        {
            WriteLine(ex.Message);
        }
        finally
        {
            if (rdr != null) rdr.Close();
            if (conn != null) conn.Close();
        }
    }
    public void ShowAvgQuantityByType()
    {
        try
        {
            string TextCom = @"select c.[Name] as CategoryName, avg(cast(p.Quantity as float)) as AvgQuantity
            from Products p
            join Category c on p.CategoryId = c.Id
            group by c.[Name]";
            SqlCommand cmd = new SqlCommand(TextCom, conn);
            conn.Open();
            rdr = cmd.ExecuteReader();
            for (int i = 0; i < rdr.FieldCount; i++)
            {
                SetCursorPosition(i * 25, CursorTop);
                Write(rdr.GetName(i) + "\t");
            }
            WriteLine();
            while (rdr.Read())
            {
                for (int i = 0; i < rdr.FieldCount; i++)
                {
                    SetCursorPosition(i * 25, CursorTop);
                    Write(rdr[i].ToString() + "\t");
                }
                WriteLine();
            }
            WriteLine();
        }
        catch (Exception ex)
        {
            WriteLine(ex.Message);
        }
        finally
        {
            if (rdr != null) rdr.Close();
            if (conn != null) conn.Close();
        }
    }
}
