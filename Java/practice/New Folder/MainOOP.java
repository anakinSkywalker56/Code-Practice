public class MainOOP{
   public static void main(String[]args){
      Car  c = new Car(4,200,"honk honk!");
      Motorcycle m = new Motorcycle(2,400,"Broom broom!");
      Vehicle v = new Vehicle(1,1,"honeybunch sugarplum");
      
      System.out.println("                       Car     |      Motorcycle");
      System.out.printf("Wheels:                 %d      |        %d\n", c.wheels(),m.wheels());
      System.out.printf("Speed kmph:           %d      |        %d\n", c.speed(),m.speed());
      System.out.printf("Sound:         %s      |        %s\n", c.sound(),m.sound());
      
      v.display();
      c.display();
   }
}