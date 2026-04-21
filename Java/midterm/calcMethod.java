public class calcMethod{

   private double price;
   
   public calcMethod(double price){
      this.price = price;
   }
   public double getPrice(){
      return this.price;
   }
   public double input(java.util.Scanner sc){
      System.out.println("Enter Sales: ");
      for(int i=0; i<3; i++){
         this.price += sc.nextDouble();
      }
      
      System.out.printf("Total sales: %.2f", this.price);
      isValid();
      return this.price;
   }
   public void isValid(){
      if(getPrice() < 1000){
         System.out.printf("\nNot Saleable");
      }
      else{
         System.out.printf("\nSalable");
      }
   }
}