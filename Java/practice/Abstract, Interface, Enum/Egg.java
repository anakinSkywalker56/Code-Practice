public class Egg implements Tuyok{
   private EggEnum type;
   
   public Egg(EggEnum type){
      this.type = type;
   }
   
   public EggEnum getType(){
      return this.type;
   }
   
   @Override
   public void tuyok(){
      System.out.println("--------Ang pagbali sa Egg--------");
   }
   
   public void displayinfo(){
      System.out.println("Your egg is: " + getType());
   }
}