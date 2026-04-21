package MessageServicePackage;

import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.beans.factory.annotation.Qualifier;
import org.springframework.context.annotation.AnnotationConfigApplicationContext;
import org.springframework.context.annotation.ComponentScan;
import org.springframework.context.annotation.Configuration;
import org.springframework.context.annotation.Primary;
import org.springframework.stereotype.Component;


@Component
interface MessageService{String sendMessage();}

@Component
@Primary
class EmailService  implements MessageService{

	@Override
	public String sendMessage() {
		return "Sending Through Email";
	}}

@Component("smsService")
class SMSService  implements MessageService{

	@Override
	public String sendMessage() {
		return "Sending Through SMS" ;
	}}

@Component
class NotificationService{
	@Autowired
	@Qualifier("smsService")
	MessageService messageService;
	
	public NotificationService(MessageService messageService) {
		super();
		this.messageService = messageService;
	}

	public String print() {
		return messageService.sendMessage();
	}
}

@Configuration
@ComponentScan
public class MainMessageService {
	public static void main(String[]args) {
		var context = new 
				AnnotationConfigApplicationContext
				(MainMessageService.class);
		
		NotificationService ns = context.getBean(NotificationService.class);
		System.out.println("Message Channel: " + ns.print());

		context.close();
	}
}
