import java.util.Scanner;

public class DemoHorses{
   public static void main(String[]args){
      Scanner sc = new Scanner(System.in);
      
      Horse horse = new Horse();
      RaceHorse rHorse = new RaceHorse();
      
      System.out.println("Horse");
      
      System.out.print("Name: "); horse.setName(sc.nextLine());
      System.out.print("Color: "); horse.setColor(sc.nextLine());
      System.out.print("Birth Year: "); horse.setBirthYear(sc.nextInt());
      
      System.out.println("Race Horse");
      
      System.out.print("Name: "); rHorse.setName(sc.next());
      System.out.print("Color: "); rHorse.setColor(sc.next());
      System.out.print("Birth Year: "); rHorse.setBirthYear(sc.nextInt());
      System.out.print("Num of races: "); rHorse.setNumOfRaces(sc.nextInt());
      
      System.out.printf("""
      Horse
      
      Name:       %s
      Color:      %s
      Birth Year: %d
      \n\n""", horse.getName(), horse.getColor(), horse.getBirthYear());
      
      System.out.printf("""
      Race Horse
      
      Name:       %s
      Color:      %s
      Birth Year: %d
      Num of races: %d
      """, rHorse.getName(), rHorse.getColor(), rHorse.getBirthYear(),rHorse.getNumOfRaces());
   }
}