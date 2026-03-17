
### Task 1

In this task, you will create a C# program that requests three names of people from the user and stores         
them in a List of objects of type Person. You need to create a `Person` class with the following properties:             
- `Id` (type: int)
- `Name` (type: string)
- `Surname` (type: string)
- `Age` (type: int)

The `Person` class should also have a method called `GetInfo()` that returns a formatted string containing the person's information.

Your program should implement the following steps:  
 
1. Create a class called `Person` with the required properties and `GetInfo()` method.
2. Inside the main program, create an List of three `Person` objects.
3. Prompt the user to enter the `Name`, `Surname`, and `Age` for each person and store the input in the corresponding objects of the array.
4. Iterate through the array of `Person` objects and print the information of each person using the `GetInfo()` method.

Write the complete C# program and test it to ensure that it works as expected.            
Make sure to use proper variable names, indentation, and code style.       

---

В этой задаче вы создадите программу C#, которая запрашивает у пользователя три имени людей и сохраняет
их в массив объектов типа Person. Вам необходимо создать класс `Person` со следующими свойствами:
- `Id` (тип: int)
- `Name` (тип: string)
- `Surname` (тип: string)
- `Age` (тип: int)

Класс Person также должен иметь метод `GetInfo()`, который возвращает форматированную строку, содержащую информацию о человеке.

Ваша программа должна реализовать следующие шаги:
 
1. Создайте класс `Person` с необходимыми свойствами и методом `GetInfo()`.
2. Внутри основной программы создайте массив из трех объектов `Person`.
3. Предложить пользователю ввести имя, фамилию и возраст для каждого человека и сохранить введенные данные в соответствующих объектах массива.
4. Перебрать массив объектов `Person` и вывести информацию о каждом человеке с помощью метода `GetInfo()`.

Напишите полную программу на C# и протестируйте ее, чтобы убедиться, что она работает должным образом.
Обязательно используйте правильные имена переменных, отступы и стиль кода.
     

---


Дар ин вазифа, шумо барномаи C# месозед, ки се ном ва синну соли одамонро аз истифодабаранда дархост мекунад, онҳоро дар рӯйхати объектҳои намуди `Person` caбт мекунад. 
Шумо бояд класси `Person`-ро бо хосиятҳои зерин созед:
- `Id` (навъи: int)
- `Name` (навъи: string)
- `Surname` (навъи: string)
- `Age` (навъи: int)

Класси `Person` инчунин бояд методе бо номи `GetInfo()` дошта бошад, ки сатри форматшудаи дорои маълумоти шахсро бармегардонад.

Барномаи шумо бояд қадамҳои зеринро иҷро кунад:
 
1. Класси бо номи `Person` бо хосиятҳои лозимӣ ва методи `GetInfo()` созед.
2. Дар дохили `Program.cs` рӯйхати се объекти `Person`-ро созед.
3. Истифодабаранда ном, насаб ва сол барои ҳар як шахс ворид кунад ва вурудро дар объектҳои мувофиқи массив нигоҳ дорад.
4. Тавассути массиви объектҳои `Person` маълумоти ҳар як шахсро бa методи `GetInfo()` чоп кунед.

Барномаи мукаммали C# -ро нависед ва онро санҷед, то боварӣ ҳосил кунед, ки он мувофиқи интизорӣ кор мекунад.
Боварӣ ҳосил кунед, ки номҳои дурусти тағирёбандаро истифода мебаред.

**Input**
```
Person 1:
Name: Shahrom
Surname: Sharipov
Age: 24
-------------------------
Person 2:
Name: Abdulloh
Surname: Abdulloev
Age: 27
-------------------------
Person 3:
Name: Alijoni
Surname: Zabiri
Age: 21
```
**Output**
```
1. Hello! My name is Shahrom Sharipov
2. Hello! My name is Abdulloh Abdulloev
3. Hello! My name is Alijoni Zabiri
```

---
### Task 2 : Application CRUD
### Section 1 

1. Create a new solution named `CRUDApplication`.

### Section 2
1. Create Class Library Project name `Domain`
2. Add a Class Library project named `Domain` to the solution.
3. Create Model folder for classes.
4. Create a class named `Student` in the Model folder.
5. Add properties such as `Id` , `Name` and `Age` to represent student information.

### Section 3 

1. Create Class Library Project name `Infrastructure` 
2. Add a Class Library project named `Infrastructure` to the solution.
3. Create a class named `StudentService` class in the `Services` folder, implement methods for CRUD operations such as `CreateStudent(Student student)`, `GetStudents()`, `UpdateStudent(Student student)`, and `DeleteStudent(int id)`.
4. Each method should handle the corresponding operation on student records.

### Section 4

1. Create a new project  `ConsoleApp`.
2. Add a project Console Application. to the solution.
3. Add a reference to the `Domain` and `Infrastructure` projects to the project `ConsoleApp` for use the functionality of the `Student` and `StudentService` class.

### Section 5

1. In the `ConsoleApp`, create instances of the `Student` class and test the CRUD methods.
2. Verify that you can create, read, update, and delete student records successfully.

Remember to break the tasks into smaller steps if needed and take it one task at a time.     
Good luck with your assignments! 📚👩‍💻👨‍💻

---

### Раздел 1

1. Создайте новое решение с именем `CRUDApplication`.

### Раздел 2
1. Создайте библиотеку классов с именем проекта `Domain`.
2. Добавьте в решение проект библиотеки классов с именем `Domain`.
3. Создайте папку `Model` для классов.
4. Создайте класс с именем `Student` в папке `Model`.
5. Добавьте такие свойства, как `Id` , `Name` и `Age`, чтобы представить информацию об учащемся.

### Раздел 3

1. Создайте библиотеку классов под названием `Infrastructure`.
2. Добавьте в решение проект библиотеки классов с именем `Infrastructure`.
3. Создайте класс с именем `StudentService` в папке `Services`, реализуйте методы для операций CRUD, таких как `CreateStudent(Student student)`, `GetStudents()`, `UpdateStudent(Student student)`, и `DeleteStudent(int id)`.
4. Каждый метод должен обрабатывать соответствующую операцию с записями учащихся.

### Раздел 4

1. Создайте новый проект консольного приложения `ConsoleApp`.
2. Добавьте консольное приложение проекта к решению.
3. Добавьте ссылку на проекты `Domain` и `Infrastructure` в `ConsoleApp` консольное приложение проекта, чтобы использовать функциональные возможности класса `Student` и `StudentService`.

### Раздел 5

1. В `ConsoleApp` создайте экземпляры класса `Student` и протестируйте методы CRUD.
2. Убедитесь, что вы можете успешно создавать, читать, обновлять и удалять записи учащихся.

Не забывайте при необходимости разбивать задачи на более мелкие этапы и выполнять их по одной задаче за раз.
Удачи в выполнении заданий! 📚👩‍💻👨‍💻

---

### Қисми 1

1. Solution бо номи `CRUDApplication` созед.

### Қисми 2
1. Лоиҳаи китобхонаи классхо `Domain`-ро созед.
2. Лоиҳаи китобхонаи классхо бо номи `Domain`-ро ба solution илова кунед.
3. Барои классхо папкаи `Model` созед.
4. Дар папкаи `Моdel` классеро бо номи `Student` созед.
5. Илова кардани хосиятҳо ба монанди `Id`, `Name` ва `Age` барои муаррифии маълумоти донишҷӯён.

### Қисми 3

1. Лоиҳаи китобхонаи классхо `Infrastructure`-ро созед.
2. Лоиҳаи китобхонаи классхо бо номи `Infrastructure`-ро ба solution илова кунед.
3. Класси `StudentService`-ро дар папкаи `Services` созед, усулҳои амалиёти CRUD-ро ба мисли `CreateStudent(Student student)`, `GetStudents()`, `UpdateStudent(Student student)` ва `DeleteStudent(int id)` амалӣ кунед.

### Қисми 4

1. Лоиҳаи нави `ConsoleApp` созед.
2. Лоиҳаи `ConsoleApp`-ро ба solution илова кунед.
3. Лоиҳаи `ConsoleApp`-ро ба лоиҳаҳои `Domain` ва `Infrastructure` пайваст кунед.

### Қисми 5

1. Дар `ConsoleApp` намунаҳои класси `Student`-ро созед ва усулҳои CRUD-ро санҷед.
2. Боварӣ ҳосил кунед, ки шумо метавонед сабтҳои донишҷӯиро бомуваффақият созед, хонед, иваз ва нест кунед.


Барори кор! 📚👩‍💻👨‍💻










 
