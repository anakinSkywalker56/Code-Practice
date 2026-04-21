public class TaxReturn {
    private String sss;
    private String lname;
    private String fname;
    private String street;
    private String city;
    private String state;
    private String zip;
    private double annual;
    private String marital;
    private double taxLiability;

    // Constructor
    public TaxReturn(String sss, String lname, String fname, String street, String city,
                          String state, String zip, double annual, String marital, double taxLiability) {
        this.sss = sss;
        this.lname = lname;
        this.fname = fname;
        this.street = street;
        this.city = city;
        this.state = state;
        this.zip = zip;
        this.annual = annual;
        this.marital = marital;
        this.taxLiability = taxLiability;
    }

    // Getters
    public String getSss() {
        return this.sss;
    }

    public String getLname() {
        return this.lname;
    }

    public String getFname() {
        return this.fname;
    }

    public String getStreet() {
        return this.street;
    }

    public String getCity() {
        return this.city;
    }

    public String getState() {
        return this.state;
    }

    public String getZip() {
        return this.zip;
    }

    public double getAnnual() {
        return this.annual;
    }

    public String getMarital() {
        return this.marital;
    }

    public double getTaxLiability() {
        return this.taxLiability;
    }
    public void scan(java.util.Scanner sc){
        do{
           System.out.print("Enter SSN number [000-00-0000]: ");
           String sss = sc.nextLine();     
           this.sss = sss;   
        }
        while(sssValid() == false);

        System.out.print("Enter last name: ");
        String ln = sc.nextLine();
        System.out.print("Enter first name: ");
        String fn = sc.nextLine();
        System.out.print("Enter Street: ");
        String str = sc.nextLine();
        System.out.print("Enter City: ");
        String ct = sc.nextLine();
        System.out.print("Enter State: ");
        String stt = sc.nextLine();
        
        this.lname = ln;
        this.fname = fn;
        this.street = str;
        this.city = ct;
        this.state = stt;
        
        
        
        
        do{
           System.out.print("Enter Zip code [00000]: ");
           String zip = sc.nextLine();
           this.zip = zip;
        }
        while(isValidZip() == false);
        
        do{
            System.out.print("Enter Annual Income: ");
            double ai = sc.nextDouble();
            this.annual = ai;
        }
        while(isValidAI() == false);
        
        do{
            System.out.print("Enter Marital Status: ");
            String ms = sc.next();
            this.marital = ms;
        }
        while(isValidMarital() == false);
        
        
    }
    public boolean isValidZip(){
        String zip = this.zip;
        String rz = zip.replaceAll("[^0-9]","");
                         
        if(rz.length() == 5){
            return true;
        }
        else{
            System.out.println("Invalid, Please re-enter!");    
            return false;
        }
        
    }
    public boolean isValidAI(){
        double annual = this.annual;
        if(annual < 0){
            System.out.println("Invalid, Please re-enter!");    
            return false;
        }  
        else{
            return true;
        }
        
    }
    public boolean isValidMarital(){
         String ms = getMarital();
         if(ms.startsWith("S")||ms.startsWith("s")||ms.startsWith("M")||ms.startsWith("m")){
            return true;
         }
         else{
            System.out.println("Invalid, Please re-enter!");
            return false;
         }
    }
    public boolean sssValid(){
        String ss = getSss();
        String regex = "\\d{3}-\\d{2}-\\d{4}";
        boolean match = ss.matches(regex);
        if(match == false){
            System.out.println("Invalid, Please re-enter!");
            return false;
        }
        else{
            return true;
        }  
    }
    public double calc(){
      String ms = getMarital();
      if(getAnnual() >= 0 && getAnnual() <= 20000){
         if(ms.startsWith("S")||ms.startsWith("s")){
            return getAnnual()*0.15;
         }
         else{
            return getAnnual()*0.14;
         }
      }
      else if(getAnnual() >= 20001 && getAnnual() <= 50000){
         if(ms.startsWith("S")||ms.startsWith("s")){
            return getAnnual()*0.22;
         }
         else{
            return getAnnual()*0.20;
         }
      } 
      else if(getAnnual() >= 50001){
         if(ms.startsWith("S")||ms.startsWith("s")){
            return getAnnual()*0.30;
         }
         else{
            return getAnnual()*0.28;
         }
      }
      else{
         return getAnnual();
      }   
    }
    public void taxReturn(){
      System.out.println("****************Tax return****************");
      System.out.println("Social Security Number: " + getSss());
      System.out.println("Last Name             : " + getLname());
      System.out.println("First Name            : " + getFname());
      System.out.println("Street                : " + getStreet());
      System.out.println("City                  : " + getCity());
      System.out.println("State                 : " + getState());
      System.out.println("Zip Code              : " + getZip());
      System.out.println("Annual Income         : " + getAnnual());
      System.out.println("Tax Liability         : " + calc());
    }
}