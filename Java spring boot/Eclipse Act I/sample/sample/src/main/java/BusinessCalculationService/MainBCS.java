package BusinessCalculationService;

import java.util.Arrays;

import org.springframework.context.annotation.AnnotationConfigApplicationContext;
import org.springframework.context.annotation.ComponentScan;
import org.springframework.context.annotation.Configuration;
import org.springframework.context.annotation.Primary;
import org.springframework.stereotype.Component;

@Component
interface DataService{int[] retrieveData();}
@Component
@Primary
class MongoDbDataService implements DataService{

	@Override
	public int[] retrieveData() {
		return new int[] {11,22,33,44,55};
	}}
@Component
class MySQLDataService implements DataService{

	@Override
	public int[] retrieveData() {
		return new int[] {1,2,3,4,5};
	}}
@Component
class BusinessCalculationService{
	DataService dataService;
	
	public BusinessCalculationService(DataService dataService) {
		super();
		this.dataService = dataService;
	}

	public int findMax() {
		return Arrays.stream(dataService.retrieveData())
				.max().orElse(0);
	}
}

@Configuration
@ComponentScan
public class MainBCS {
	public static void main(String[]args) {
		var context = new 
				AnnotationConfigApplicationContext
				(MainBCS.class);
		
		BusinessCalculationService bcs = context.getBean(BusinessCalculationService.class);
		System.out.println("Max value: " + bcs.findMax());

		context.close();
	}
}