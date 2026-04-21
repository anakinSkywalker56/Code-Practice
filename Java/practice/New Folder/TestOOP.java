import java.util.*;

public class TestOOP{
   public static void main(String[]args){
      Mamal m1 = new Mamal();
      System.out.println(m1.getDna());
      m1.walk();
      Amphibian a1 = new Amphibian();
      a1.walk();
      /////////////////////////////////////////////
      Mamal m2 = new Mamal(); // create a new instance = create a new copy
      
      m1.setDna(13);
      m2.setDna(12); // instance = copy, instance method
      System.out.printf("%d %d", m1.getDna(), m2.getDna());
   }
}