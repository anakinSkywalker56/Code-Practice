public class Payment{
   private int cashBalance;
   private int cashPayment;
   private int paymentPeriod;
   private String paymentStatus;
   
   public Payment(int cashBalance, int cashPayment, int paymentPeriod, String paymentStatus){
      this.cashBalance = cashBalance;
      this.cashPayment = cashPayment;
      this.paymentPeriod = paymentPeriod;
      this.paymentStatus = paymentStatus;
   }
   /*
   daghan og sulod cash balance
   
   first:
   initial cash balance is ang paymentPeriod()
   
   second:
   if mo bayad ang tenant og rent, then ma sud na sa cashPayment()
   and then ang paymentPeriod() - cashPayment()
   ang mahibilin maoy himoong cashBalance, 
   
   third:
   ang cashBalance is dinhi ma monitor if naa pay baronon
   pwede sd ni siya ma negative in case ang tenant kay 
   gusto mo advance og bayad
   
   */
   
   public int cashBalance(){ 
      return this.cashBalance;
   }
   public int cashPayment(){ // dire mo bayad ang tenant og cash
      return this.cashPayment;
   }
   public int paymentPeriod(){ // dire e calculate pila ka buwan nag stay ang tenant sa iyang apartment, static, 30k per month
      return this.cashPayment;
   }
   public String paymentStatus(){ // paid, unpaid, overdue, evicted
      return this.paymentStatus;
   }
}