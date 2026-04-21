public class Tenant{
   private int tenantID;
   private String tenantName;
   private int contactNum;
   
   public Tenant(int tenantID, String tenantName, int contactNum){
      this.tenantID = tenantID;
      this.tenantName = tenantName;
      this.contactNum = contactNum;
   }
   public int tenantID(){
      return this.tenantID();
   }
   public String tenantName(){
      return this.tenantName;
   }
   public int contactNum(){
      return this.contactNum;
   }
}