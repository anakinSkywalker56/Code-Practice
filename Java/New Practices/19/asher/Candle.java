public class Candle{
   protected String color;
   protected double height;
   protected double price;
   
   public void setColor(String color){
      this.color=color;
   }
   public void setHeight(double height){
      this.height=height;
      price = height * 2;
   }
   
   public String getColor(){
      return this.color;
   }
   public double getHeight(){
      return this.height;
   }
   public double getPrice(){
      return this.price;
   }
}