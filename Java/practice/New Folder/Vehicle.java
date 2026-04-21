public class Vehicle{
   private int wheels, speed;
   private String sound;
   
   //Constructor note: you can put constructor if naay super sa subclass
   public Vehicle(int wheels,int speed,String sound){
      this.wheels = wheels;
      this.speed = speed;
      this.sound = sound;
   }
   public String sound(){
      return this.sound;
   }
   public int wheels(){
      return this.wheels;
   }
   public int speed(){
      return this.speed;
   }
   public void display(){
      System.out.println("honk honk motherfucker");
   }
   
}