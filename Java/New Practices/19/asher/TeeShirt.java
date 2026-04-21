public class TeeShirt{
   private int order_num;
   private String size;
   private String color;
   private double price;
   
   public int getOrderNum(){return this.order_num;}
   public String getSize(){return this.size;}
   public String getColor(){return this.color;}
   public double getPrice(){return this.price;}
   
   public void setOrderNum(int order_num){this.order_num=order_num;}
   public void setSize(String size){
      this.size = size;
      if(size.equalsIgnoreCase("XXL") || size.equalsIgnoreCase("XXXL")){price = 22.99;}
      else{price = 19.99;}
   }
   public void setColor(String color){this.color=color;}
   public void setPrice(double price){this.price=price;}
}