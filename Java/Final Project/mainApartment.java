public class mainApartment{
   public static void main(String[]args){
      
   }
}

/*
   expected output:
   
   Receipt:
   Room Number: 3 //in
   
   Occupied
   if(naay input ang Tenant name, then Occupied){
      If ang Tenant kay wla pa ni bayad beyond 30 days, Unpaid (Yellow)
      else Beyond 38 days Evict (Red)
      (Payment Status)
   }
   
   Tenant: John Anakin //in
   Tenant ID: 00000003 //in
   Contact No. 09995905913 //in
   
   Date Occupied: 10/21/24 //JSpinner
   Date Vacated: -- //JSpinner
   
   e minus ang DO sa DV then ang answer kay e divide by 30 (Payment Period),
   mutiply by 30,000 (Cash Balance)
   
   Cash Balance: 30,000 
   Payment Period: 1 month
   
   If ang Tenant kay wla pa ni bayad beyond 30 days, Unpaid (Yellow)
   if Beyond 38 days Evict (Red)
   (Payment Status)
    
   Payment Status: Unpaid
   
   ----Payment----
   Input Cash Payment: _30,000_
   
   ang Value sa Cash payment kay e minus sa Cash balance
   if ni input sa cash payment, then ang e status e reset to paid.
   
   Cash Balance: 0.00
   Payment Status: Paid
   Thank you, and God Bless!
*/