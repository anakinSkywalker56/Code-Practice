public class SB{
   private String s1, s2, key;
   
   public SB(String s1, String s2, String key){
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
   
   public void AppendSb(){
      StringBuilder sb = new StringBuilder();
      
      sb.append(getS1().substring(getS1().indexOf(key), getS1().length())).append(getS2().substring(getS2().indexOf(key), getS2().length()));
      System.out.println(sb
      );
   }
}