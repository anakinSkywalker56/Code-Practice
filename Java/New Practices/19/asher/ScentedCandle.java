public class ScentedCandle extends Candle{
   private String scent;
   
   @Override
   public void setHeight(double height){
      this.height=height;
      this.price = height * 3;
   }
   
   void setScent(String scent) {
      this.scent = scent;
   }
   
   String getScent() {
      return this.scent;
   }
}