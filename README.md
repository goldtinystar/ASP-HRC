# HR Central Exam

Welcome to your HR Central Exam repository.

This is a very simple application that involves a few main components:

* A Database (SQL Server)
* An API (C# ASP.NET Core)
* A Front-end (C# ASP.NET Core with AngularJS)

## What You Will Need

In order to build and run this project you will need:

* .NET 8
* IDE of your choice (Visual Studio is recommended)
* Node (any version should work, but we have tested with v18.17.0)
* NPM (any version should work, but we have tested with v9.6.7)
* Some kind of local database (we used SQL Server)
  * The schema is available as a project in the solution

To run it all, you'll need to start both the API and UI projects, and in your console you will need to run `"npm run dev"` from the UI project folder.

## What is in the test

The test contains a series of tasks (see 'The Tasks' below). For each task, you should submit a pull request with your code commits that address that specific task only.

Your pull request should be named similarly to the task it addresses. For example "Task 1 - optimise home page" would be perfectly fine.

Your pull request description should contain any justifications, assumptions, or thought processes you wish to explain about the code - but this is not a requirement.

Complete these tasks in any order you like.

## The Tasks

Submit a Pull Request for each of the below tasks:

* Task 1 - The home page is working, but it is slow. There are many thousands, of posts each with varying numbers of comments. Make it fast.

* Task 2 - We would like users to be able to add attachments to comments when posting. Implement a feature to allow this. This product would be deployed to a distributed cloud service, which you might keep in mind when implementing this feature.

* Task 3 - Dates/Times on comments are incorrect, please fix this.

* Task 4 - When you click the author's name on a comment, it takes you to a page where you can view the most recent 10 comments by that author. Find out why these links don't work, fix the code, and introduce a unit test to ensure it remains working in the future.

## Questions or Issues

If you have any questions or issues regarding this exercise, please direct them to developers@hrcentral.com.au