namespace AssignmentOOP1;

public class Ticket
{
    public string MovieName { get; set; }
    public TicketType Type { get; set; }
    public Seat  Seat { get; set; }
    private double Price { get; set; }
    public double total;
    

    public Ticket(string movieName, TicketType type, Seat seat , double price)
    {
        MovieName = movieName;
        Type = type;
        Seat = seat;
        Price = price;
    }
    public Ticket (string movieName) : this(movieName, TicketType.Standard, new Seat('A', 1), 10.0)
    {
        
    }

    public double CalcTotal(double taxPercent)
    {

        this.total = Price + (Price * taxPercent / 100); 
        return total;
    }
    public void ApplyDiscount( double discountAmount )
    {
        if (discountAmount > 0 && discountAmount <= Price)
        {
            Price -= discountAmount;
            discountAmount = 0;
        }
        
    }

    public void PrintTicket()
    {
       
        Console.WriteLine("Movie: " + MovieName);
        Console.WriteLine("Type: " + Type);
        Console.WriteLine("Seat: " + Seat.Row + Seat.Number);
        Console.WriteLine("Price: " + Price);

    }
    
   
}