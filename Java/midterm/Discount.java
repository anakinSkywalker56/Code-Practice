public class Discount{
   private double discount, price, disRate = 0.10;
  
   
   public Discount(double price){
      this.price = price;
   }
   public double price(){
      return this.price;
   }
   
   public double input(java.util.Scanner sc){
      System.out.print("Enter value for price: ");
      this.price = sc.nextDouble();
      double dis = price()*disRate;
      System.out.printf("Discount is          : %.2f", dis);
      return dis;
      
      
   }
}