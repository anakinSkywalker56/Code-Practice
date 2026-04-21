public class Backbone{
   private int num1;
   
   public Backbone(int num1){
      this.num1 = num1;
   }
   public int getNum1(){
      return this.num1;
   }
   public void display(){
      System.out.println("Num 1 is: " + getNum1());
   }
}