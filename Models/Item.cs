namespace WALID_DEVBOX.Models;

public class Item{ 

    public int Id {get; set ;}  

    public string Name {get; set ;}  

    public string Description { get; set; }

    public string Location { get; set; }

    public int CategoryId { get; set; } 

    public Category? Category { get ; set;}

    public ICollection<Claim> Claims { get; set; } = new List<Claim>();

}