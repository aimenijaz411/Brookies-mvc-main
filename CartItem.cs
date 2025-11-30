using Brookies.Models;
using System.ComponentModel.DataAnnotations.Schema;

public class CartItem
{
    public int Id 
    { 
        get;
        set;
    } 

    public int ProductID 
    {
        get;
        set;
    }

    public string ProductName 
    {
        get;
        set;
    }

    public decimal Price 
    { 
        get;
        set; 
    }

    public int Quantity 
    {
        get;
        set;
    }

    public int OrderID 
    { 
        get;
        set;
    }  

    [ForeignKey("OrderID")]
    public Order Order 
    { 
        get;
        set;
    }  
}