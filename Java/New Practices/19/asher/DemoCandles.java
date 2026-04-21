import java.util.*;

public class DemoCandles {
   public static void main(String[] args) {
      Scanner sc = new Scanner(System.in);
      
      Candle candle = new Candle();
      ScentedCandle scentedCandle = new ScentedCandle();
      
      System.out.println("Candle");
      
      System.out.print("Color: "); candle.setColor(sc.next());
      System.out.print("Height: "); candle.setHeight(sc.nextDouble());
      
      System.out.println("Scented Candle");
      
      System.out.print("Color: "); scentedCandle.setColor(sc.next());
      System.out.print("Height: "); scentedCandle.setHeight(sc.nextDouble());
      
      System.out.println("""
      Select Scent
      [1]gardenia
      [2]strawberry
      [3]coffee
      [4]vanilla
      """);
      
      scentedCandle.setScent(sc.next());
      
      System.out.printf("Candle: \nColor: %s \nHeight: %.2f in \nPrice: %.2f\n\n", candle.getColor(), candle.getHeight(), candle.getPrice());
      System.out.printf("Scented Candle: \nColor: %s \nHeight: %.2f in \nPrice: %.2f \nScent: %s\n", scentedCandle.getColor(), scentedCandle.getHeight(), scentedCandle.getPrice(), scentedCandle.getScent());
   }
}