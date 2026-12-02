The project – 
The current project is a .NET Core Web API application in Visual Studio that’s supported with Swagger UI for the website. This project uses a local 
dB API that was provided by the instructor to teach us how Web APIs are used at an enterprise level. It uses some auto-configurated dB context for 
our models and built inside is a controller, a repository pattern, a service pattern, and DTO to complete the project.

Dev Team – 

Solo Dev Project
Team We’re so done for…

Lead Developer: Malik Sultan
Operations Specialist: Malik Sultan

Project Vision –
The sales performance tracker is a system that’s able to grab data from our current API and convert it into a readable UI that our sales 
representatives can view our most loyal customers who have given us business. The tracker can see view and filter through big spending customers. This 
is so our sales team can prioritize the customers who have given us a substantial amount of business. 

Current Features –

-	Default program displays all customers based on highest spent
-	Filters through customers based on minimum spent which is chosen by the user
-	Filters through customers based on orders which is chosen by the user 
-	Can filter through by inputting both the minimum orders and minimum spent by a customer which is input by the user
-	When there are no customers that meet the criteria it display’s a custom error message

Branching Convention –

Master - master (main) was an automatic name Visual Studio listed. It serves as the main branch where finished and read code goes to.

Working Branch – This is the branch I’d use for code that’s currently being worked on. It can contain unfinished features, bugs, non-passed tests, etc.

Test Branch – Currently the test branch is empty, but its intended purpose is for any extra features, updates, or new features that are excluded from 
the current sprint. For example, I’m currently working on .NET 10.0.13, If I wanted to try and update it to .NET 11.0.x then I’d use the test branch to 
update code and test if it works.

Kirbzo-Patch-1 - It's an auto-generated branch by Git Action Workflows to place the donet yml file into a branch
