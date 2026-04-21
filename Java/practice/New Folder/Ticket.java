public class Ticket{
   private int vehicle, distance;
   private String from, to;
   private double price, finalPrice;
   
   //bus = price+distance
   //airplane = price*0.10 gas
   // boat as is
   
   public Ticket(int vehicle,int distance,String from,String to,double price){
      this.vehicle = vehicle;
      this.distance = distance;
      this.from = from;
      this.to = to;
      this.price = price;
   }
   public double getFinalPrice(){
      return finalPrice;
   }
   public void display(){
      System.out.println("Transaction Summary:");
      switch(this.vehicle){
         case 1:
            System.out.println("Mode of transportation: Bus");
            finalPrice = this.price+this.distance;
            break;
         case 2:
            System.out.println("Mode of transportation: Boat");
            finalPrice = this.price;
            break;
         case 3:
            System.out.println("Mode of transportation: Airplane");
            finalPrice = this.price+(this.price*0.10);
            break;
         default:
            System.out.println("Invalid Choice!");
            break;
      }
      System.out.printf("Location From: %s\n", this.from);
      System.out.printf("Location to: %s\n", this.to);
      System.out.printf("Fare: %.0f\n", this.price);
   }
}