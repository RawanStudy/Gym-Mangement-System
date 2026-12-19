namespace Gym__Mangement_System.Entities
{
    public  abstract class Address
    {
        public string Country { get; set;  }
        public string City { get; set;  }
        public string Street { get; set;  }
        public int BuildingNumber { get; set; }
    }
}