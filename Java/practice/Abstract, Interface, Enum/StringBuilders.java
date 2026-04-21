public class StringBuilders{
   private String s1, s2, key;
   
   public StringBuilders(String s1, String s2, String key){
      this.s1 = s1;
      this.s2 = s2;
      this.key = key;
   }
   
   public String getS1(){
      return this.s1;
   }
   public String getS2(){
      return this.s2;
   }
   public String getKey(){
      return this.key;
   }
   
   public void printSB(){
      StringBuilder sb = new StringBuilder();
      
      //sb(world+worldhello)
      
      sb.append(getS1().substring(getS1().indexOf(getKey()),getS1().length()));
      sb.append(getS2().substring(getS2().indexOf(getKey()),getS2().length()));
      System.out.print(sb);
   }
}