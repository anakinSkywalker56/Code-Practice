public class Car extends Vehicle{
   public Car(int wheels,int speed,String sound){
      super(wheels, speed, sound);
   }
   @Override
   public void display(){
      System.out.println("respectfully honk honk");
   }
}

// superclass = parent
// subclass = child
// ang child kay mo basa sa parentclass


// use of @Override

// use of super()