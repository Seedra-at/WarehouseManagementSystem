using Spectre.Console;
using System;
using System.Collections.Generic;
using WarehouseManagementSystem.Enums;
using WarehouseManagementSystem.Exceptions;
using WarehouseManagementSystem.Interfaces;
using WarehouseManagementSystem.Models;
using WarehouseManagementSystem.Services;
using WarehouseManagementSystem.Storage;

namespace WarehouseManagementSystem.UI
{
    public class ConsoleUI
    {
        private readonly CategoryService categoryService;
        private readonly ProductService productService;
        private readonly OrderService orderService;
        private readonly UserService userService;
        private readonly ReportService reportService;
        private readonly ReturnService returnService;
        private readonly FileManager fileManager;

        public ConsoleUI()
        {
            fileManager = new FileManager();
            categoryService = new CategoryService();
            productService = new ProductService();
            orderService = new OrderService(productService);
            userService = new UserService();
            reportService = new ReportService(orderService);
            returnService = new ReturnService(orderService, productService);

            LoadData();
        }

        private void LoadData()
        {
            try
            {
                categoryService.LoadCategories(fileManager.LoadCategories());
                productService.LoadProducts(fileManager.LoadProducts());
                orderService.LoadOrders(fileManager.LoadOrders());
                userService.LoadUsers(fileManager.LoadUsers());
                returnService.LoadReturns(fileManager.LoadReturns());
            }
            catch (Exception ex)
            {
                AnsiConsole.MarkupLine($"[red]Error loading data: {ex.Message}[/]");
            }
        }

        private void SaveData()
        {
            try
            {
                fileManager.SaveCategories(categoryService.GetAllCategories());
                fileManager.SaveProducts(productService.GetAllProducts());
                fileManager.SaveOrders(orderService.GetAllOrders());
                fileManager.SaveUsers(userService.GetAllUsers());
                fileManager.SaveReturns(returnService.GetAllReturns());
            }
            catch (Exception ex)
            {
                AnsiConsole.MarkupLine($"[red]Error saving data: {ex.Message}[/]");
            }
        }

        public void Run()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            while (true)
            {
                if (userService.GetCurrentUser() == null)
                {
                    ShowLoginScreen();
                }
                else
                {
                    ShowMainMenu();
                }
            }
        }

        private void ShowLoginScreen()
        {
            Console.Clear();

            var panel = new Panel("[bold blue]Warehouse Management System[/]")
            {
                Border = BoxBorder.Double,
                Padding = new Padding(2, 1)
            };
            AnsiConsole.Write(panel);

            AnsiConsole.WriteLine();

            string username = AnsiConsole.Ask<string>("Username:");
            string password = AnsiConsole.Prompt(
                new TextPrompt<string>("Password:")
                    .Secret()
            );

            try
            {
                if (userService.Login(username, password))
                {
                    AnsiConsole.MarkupLine("[green]Login successful![/]");
                    System.Threading.Thread.Sleep(1000);
                }
            }
            catch (Exception ex)
            {
                AnsiConsole.MarkupLine($"[red]{ex.Message}[/]");
                AnsiConsole.WriteLine("Press any key to continue...");
                Console.ReadKey();
            }
        }

        private void ShowMainMenu()
        {
            Console.Clear();
            User currentUser = userService.GetCurrentUser();
            var panel = new Panel($"[bold green]Welcome {currentUser.FullName}[/]")
            {
                Border = BoxBorder.Rounded
            };
            AnsiConsole.Write(panel);

            List<string> choices = new List<string>
            {
      
                "1. Point of Sale (POS)",
                "2. Manage Orders",
                "3. Return Operations",
              
            };

            if (userService.IsAdmin())
            {
                choices.Add("4. Manage Users");
                choices.Add("5.Manage Products ");
                choices.Add("6.Manage Categories");
                choices.Add("7.Reports ");
            }

            choices.Add("8. Logout");
            choices.Add("9. Exit");

            var choice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("[yellow]Main Menu:[/]")
                    .AddChoices(choices)
            );

            switch (choice[0])
            {
                case '1': ManageCategories(); break;
                case '2': ManageProducts(); break;
                case '3': ShowPOS(); break;
                case '4': ManageOrders(); break;
                case '5': ManageReturns(); break;
                case '6': ShowReports(); break;
                case '7': if (userService.IsAdmin()) ManageUsers(); break;
                case '8':
                    userService.Logout();
                    AnsiConsole.MarkupLine("[yellow]Logged out[/]");
                    System.Threading.Thread.Sleep(1000);
                    break;
                case '9':
                    SaveData();
                    Environment.Exit(0);
                    break;
            }
        }

        private void ManageCategories()
        {
            while (true)
            {
                Console.Clear();
                AnsiConsole.Write(new Spectre.Console.Rule("[blue]Category Management[/]").RuleStyle("blue"));
                AnsiConsole.WriteLine();

                var choice = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .AddChoices(new[] {
                            "1. View All Categories",
                            "2. Add New Category",
                            "3. Update Category",
                            "4. Delete Category",
                            "5. Back"
                        })
                );

                try
                {
                    switch (choice[0])
                    {
                        case '1': ShowCategories(); break;
                        case '2': AddCategory(); break;
                        case '3': UpdateCategory(); break;
                        case '4': DeleteCategory(); break;
                        case '5':
                            SaveData();
                            return;
                    }
                }
                catch (Exception ex)
                {
                    AnsiConsole.MarkupLine($"[red]Error: {ex.Message}[/]");
                    AnsiConsole.WriteLine("Press any key to continue...");
                    Console.ReadKey();
                }
            }
        }

        private void ShowCategories()
        {
            var categories = categoryService.GetAllCategories();

            if (categories.Count == 0)
            {
                AnsiConsole.MarkupLine("[yellow]No categories found[/]");
            }
            else
            {
                var table = new Table();
                table.AddColumn("ID");
                table.AddColumn("Name");
                table.AddColumn("Description");

                foreach (var cat in categories)
                {
                    table.AddRow(cat.Id.ToString(), cat.Name, cat.Description ?? "");
                }

                AnsiConsole.Write(table);
            }

            AnsiConsole.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
        private void AddCategory()
        {
            AnsiConsole.WriteLine();
            string name = AnsiConsole.Ask<string>("Category Name:");
            string description = AnsiConsole.Ask<string>("Description:");

            categoryService.AddCategory(name, description);
            AnsiConsole.MarkupLine("[green]Category added successfully![/]");
            System.Threading.Thread.Sleep(1000);
        }

        private void UpdateCategory()
        {
            ShowCategories();

            int id = AnsiConsole.Ask<int>("Category ID:");
            string name = AnsiConsole.Ask<string>("New Name:");
            string description = AnsiConsole.Ask<string>("New Description:");

            categoryService.UpdateCategory(id, name, description);
            AnsiConsole.MarkupLine("[green]Category updated successfully![/]");
            System.Threading.Thread.Sleep(1000);
        }

        private void DeleteCategory()
        {
            ShowCategories();

            int id = AnsiConsole.Ask<int>("Category ID to delete:");

            if (AnsiConsole.Confirm("Are you sure?"))
            {
                categoryService.DeleteCategory(id);
                AnsiConsole.MarkupLine("[green]Category deleted successfully![/]");
                System.Threading.Thread.Sleep(1000);
            }
        }

        private void ManageProducts()
        {
            while (true)
            {
                Console.Clear();
                AnsiConsole.Write(new Spectre.Console.Rule("[blue]Product Management[/]").RuleStyle("blue"));
                AnsiConsole.WriteLine();

                var choice = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .AddChoices(new[] {
                            "1. View All Products",
                            "2. Add New Product",
                            "3. Update Product",
                            "4. Delete Product",
                            "5. Back"
                        })
                );

                try
                {
                    switch (choice[0])
                    {
                        case '1': ShowProducts(); break;
                        case '2': AddProduct(); break;
                        case '3': UpdateProduct(); break;
                        case '4': DeleteProduct(); break;
                        case '5':
                            SaveData();
                            return;
                    }
                }
                catch (Exception ex)
                {
                    AnsiConsole.MarkupLine($"[red]Error: {ex.Message}[/]");
                    AnsiConsole.WriteLine("Press any key to continue...");
                    Console.ReadKey();
                }
            }
        }

        private void ShowProducts()
        {
            var products = productService.GetAllProducts();

            if (products.Count == 0)
            {
                AnsiConsole.MarkupLine("[yellow]No products found[/]");
            }
            else
            {
                var table = new Table();
                table.AddColumn("ID");
                table.AddColumn("Name");
                table.AddColumn("Category");
                table.AddColumn("Price");
                table.AddColumn("Cost");
                table.AddColumn("Quantity");

                foreach (var prod in products)
                {
                    var category = categoryService.GetCategoryById(prod.CategoryId);
                    string categoryName = category != null ? category.Name : "Unknown";

                    table.AddRow(
                        prod.Id.ToString(),
                        prod.Name,
                        categoryName,
                        prod.Price.ToString("F2"),
                        prod.Cost.ToString("F2"),
                        prod.Quantity.ToString()
                    );
                }

                AnsiConsole.Write(table);
            }
            AnsiConsole.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        private void AddProduct()
        {
            var categories = categoryService.GetAllCategories();
            if (categories.Count == 0)
            {
                AnsiConsole.MarkupLine("[red]Please add a category first[/]");
                System.Threading.Thread.Sleep(2000);
                return;
            }

            AnsiConsole.WriteLine();
            string name = AnsiConsole.Ask<string>("Product Name:");

            var categoryChoices = new List<string>();
            foreach (var cat in categories)
            {
                categoryChoices.Add($"{cat.Id}. {cat.Name}");
            }

            string selectedCategory = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Select Category:")
                    .AddChoices(categoryChoices)
            );

            int categoryId = int.Parse(selectedCategory.Split('.')[0]);
            decimal price = AnsiConsole.Ask<decimal>("Price:");
            decimal cost = AnsiConsole.Ask<decimal>("Cost:");
            int quantity = AnsiConsole.Ask<int>("Quantity:");

            productService.AddProduct(name, categoryId, price, cost, quantity);
            AnsiConsole.MarkupLine("[green]Product added successfully![/]");
            System.Threading.Thread.Sleep(1000);
        }

        private void UpdateProduct()
        {
            ShowProducts();

            int id = AnsiConsole.Ask<int>("Product ID:");
            string name = AnsiConsole.Ask<string>("New Name:");
            int categoryId = AnsiConsole.Ask<int>("Category ID:");
            decimal price = AnsiConsole.Ask<decimal>("Price:");
            decimal cost = AnsiConsole.Ask<decimal>("Cost:");
            int quantity = AnsiConsole.Ask<int>("Quantity:");

            productService.UpdateProduct(id, name, categoryId, price, cost, quantity);
            AnsiConsole.MarkupLine("[green]Product updated successfully![/]");
            System.Threading.Thread.Sleep(1000);
        }

        private void DeleteProduct()
        {
            ShowProducts();

            int id = AnsiConsole.Ask<int>("Product ID to delete:");

            if (AnsiConsole.Confirm("Are you sure?"))
            {
                productService.DeleteProduct(id);
                AnsiConsole.MarkupLine("[green]Product deleted successfully![/]");
                System.Threading.Thread.Sleep(1000);
            }
        }

        private void ShowPOS()
        {
            while (true)
            {
                Console.Clear();
                AnsiConsole.Write(new Spectre.Console.Rule("[green]Point of Sale - POS[/]").RuleStyle("green"));
                AnsiConsole.WriteLine();

                var cart = orderService.GetCurrentCart();

                if (cart.Count > 0)
                {
                    AnsiConsole.MarkupLine("[yellow]Shopping Cart:[/]");
                    var table = new Table();
                    table.AddColumn("#");
                    table.AddColumn("Product");
                    table.AddColumn("Quantity");
                    table.AddColumn("Price");
                    table.AddColumn("Total");

                    for (int i = 0; i < cart.Count; i++)
                    {
                        var item = cart[i];
                        table.AddRow(
                            (i + 1).ToString(),
                            item.ProductName,
                            item.Quantity.ToString(),
                            item.Price.ToString("F2"),
                            item.GetTotal().ToString("F2")
                        );
                    }

                    AnsiConsole.Write(table);
                    AnsiConsole.MarkupLine($"\n[bold]Total: {orderService.CalculateTotal():F2}[/]");
                    AnsiConsole.WriteLine();
                }
                var choice = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .AddChoices(new[] {
                            "1. Add Product",
                            "2. Remove from Cart",
                            "3. Complete Purchase",
                            "4. Clear Cart",
                            "5. Back"
                        })
                );

                try
                {
                    switch (choice[0])
                    {
                        case '1': AddToCart(); break;
                        case '2': RemoveFromCart(); break;
                        case '3': CompletePurchase(); return;
                        case '4':
                            if (AnsiConsole.Confirm("Clear cart?"))
                            {
                                orderService.ClearCart();
                                AnsiConsole.MarkupLine("[yellow]Cart cleared[/]");
                                System.Threading.Thread.Sleep(1000);
                            }
                            break;
                        case '5':
                            if (cart.Count > 0 && !AnsiConsole.Confirm("Cart is not empty. Exit anyway?"))
                            {
                                break;
                            }
                            return;
                    }
                }
                catch (Exception ex)
                {
                    AnsiConsole.MarkupLine($"[red]Error: {ex.Message}[/]");
                    AnsiConsole.WriteLine("Press any key to continue...");
                    Console.ReadKey();
                }
            }
        }

        private void AddToCart()
        {
            var products = productService.GetAllProducts();
            if (products.Count == 0)
            {
                AnsiConsole.MarkupLine("[red]No products available[/]");
                System.Threading.Thread.Sleep(2000);
                return;
            }

            AnsiConsole.WriteLine();

            var productChoices = new List<string>();
            foreach (var prod in products)
            {
                if (prod.Quantity > 0)
                {
                    productChoices.Add($"{prod.Id}. {prod.Name} - Available: {prod.Quantity}");
                }
            }

            if (productChoices.Count == 0)
            {
                AnsiConsole.MarkupLine("[red]All products are out of stock[/]");
                System.Threading.Thread.Sleep(2000);
                return;
            }

            string selectedProduct = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Select Product:")
                    .AddChoices(productChoices)
            );

            int productId = int.Parse(selectedProduct.Split('.')[0]);
            int quantity = AnsiConsole.Ask<int>("Quantity:");

            var product = productService.GetProductById(productId);
            orderService.AddItem(product, quantity);

            AnsiConsole.MarkupLine("[green]Product added to cart![/]");
            System.Threading.Thread.Sleep(1000);
        }

        private void RemoveFromCart()
        {
            var cart = orderService.GetCurrentCart();
            if (cart.Count == 0)
            {
                AnsiConsole.MarkupLine("[yellow]Cart is empty[/]");
                System.Threading.Thread.Sleep(1000);
                return;
            }

            int index = AnsiConsole.Ask<int>("Item number in cart:") - 1;
            orderService.RemoveFromCart(index);
            AnsiConsole.MarkupLine("[green]Item removed from cart![/]");
            System.Threading.Thread.Sleep(1000);
        }

        private void CompletePurchase()
        {
            if (orderService.GetCurrentCart().Count == 0)
            {
                AnsiConsole.MarkupLine("[red]Cart is empty[/]");
                System.Threading.Thread.Sleep(2000);
                return;
            }
            string customerName = AnsiConsole.Ask<string>("Customer Name:");

            string paymentChoice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Payment Method:")
                    .AddChoices(new[] { "Cash", "Credit Card" })
            );

            IPayment payment = paymentChoice == "Cash" ?
                (IPayment)new CashPayment() : (IPayment)new CardPayment();

            try
            {
                Order order = orderService.CompleteOrder(customerName, payment);

                Console.Clear();
                AnsiConsole.Write(new Panel(order.GenerateInvoice())
                {
                    Border = BoxBorder.Double,
                    BorderStyle = new Style(Color.Green)
                });

                SaveData();

                AnsiConsole.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
            }
            catch (Exception ex)
            {
                AnsiConsole.MarkupLine($"[red]Error: {ex.Message}[/]");
                AnsiConsole.WriteLine("Press any key to continue...");
                Console.ReadKey();
            }
        }

        private void ManageOrders()
        {
            Console.Clear();
            AnsiConsole.Write(new Spectre.Console.Rule("[blue]Order Management[/]").RuleStyle("blue"));
            AnsiConsole.WriteLine();

            var orders = orderService.GetAllOrders();

            if (orders.Count == 0)
            {
                AnsiConsole.MarkupLine("[yellow]No orders found[/]");
            }
            else
            {
                var table = new Table();
                table.AddColumn("ID");
                table.AddColumn("Customer");
                table.AddColumn("Date");
                table.AddColumn("Amount");
                table.AddColumn("Payment");

                foreach (var order in orders)
                {
                    table.AddRow(
                        order.Id.ToString(),
                        order.CustomerName,
                        order.OrderDate.ToString("dd/MM/yyyy HH:mm"),
                        order.GetTotal().ToString("F2"),
                        order.PaymentMethod
                    );
                }

                AnsiConsole.Write(table);
            }

            AnsiConsole.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        private void ManageReturns()
        {
            while (true)
            {
                Console.Clear();
                AnsiConsole.Write(new Spectre.Console.Rule("[red]Return Operations[/]").RuleStyle("red"));
                AnsiConsole.WriteLine();

                var choice = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .AddChoices(new[] {
                            "1. Create New Return",
                            "2. View All Returns",
                            "3. Search Customer Returns",
                            "4. Back"
                        })
                );

                try
                {
                    switch (choice[0])
                    {
                        case '1': CreateNewReturn(); break;
                        case '2': ShowAllReturns(); break;
                        case '3': SearchCustomerReturns(); break;
                        case '4':
                            SaveData();
                            return;
                    }
                }
                catch (Exception ex)
                {
                    AnsiConsole.MarkupLine($"[red]Error: {ex.Message}[/]");
                    AnsiConsole.WriteLine("Press any key to continue...");
                    Console.ReadKey();
                }
            }
        }
        private void CreateNewReturn()
        {
            var orders = orderService.GetAllOrders();
            if (orders.Count == 0)
            {
                AnsiConsole.MarkupLine("[yellow]No orders available for return[/]");
                System.Threading.Thread.Sleep(2000);
                return;
            }

            AnsiConsole.MarkupLine("[yellow]Available Orders:[/]");
            var table = new Table();
            table.AddColumn("Order ID");
            table.AddColumn("Customer");
            table.AddColumn("Date");
            table.AddColumn("Amount");

            foreach (var order in orders)
            {
                table.AddRow(
                    order.Id.ToString(),
                    order.CustomerName,
                    order.OrderDate.ToString("dd/MM/yyyy"),
                    order.GetTotal().ToString("F2")
                );
            }
            AnsiConsole.Write(table);

            int orderId = AnsiConsole.Ask<int>("\nOrder ID to return:");
            Order selectedOrder = orderService.GetOrderById(orderId);

            if (selectedOrder == null)
            {
                throw new InvalidInputException("Order not found");
            }

            AnsiConsole.MarkupLine($"\n[yellow]Products in Order #{orderId}:[/]");
            var itemsTable = new Table();
            itemsTable.AddColumn("#");
            itemsTable.AddColumn("Product");
            itemsTable.AddColumn("Quantity");
            itemsTable.AddColumn("Price");

            int index = 1;
            foreach (var item in selectedOrder.Items)
            {
                itemsTable.AddRow(
                    index.ToString(),
                    item.ProductName,
                    item.Quantity.ToString(),
                    item.Price.ToString("F2")
                );
                index++;
            }
            AnsiConsole.Write(itemsTable);

            List<ReturnItem> returnItems = new List<ReturnItem>();

            while (AnsiConsole.Confirm("\nAdd product to return?"))
            {
                int itemIndex = AnsiConsole.Ask<int>("Product number:") - 1;

                if (itemIndex < 0 || itemIndex >= selectedOrder.Items.Count)
                {
                    AnsiConsole.MarkupLine("[red]Invalid product number[/]");
                    continue;
                }

                var orderItem = selectedOrder.Items[itemIndex];
                int quantity = AnsiConsole.Ask<int>($"Return quantity (max {orderItem.Quantity}):");

                ReturnItem returnItem = new ReturnItem(
                    orderItem.ProductId,
                    orderItem.ProductName,
                    quantity,
                    orderItem.Price
                );

                returnItems.Add(returnItem);
                AnsiConsole.MarkupLine("[green]Product added to return list[/]");
            }

            if (returnItems.Count == 0)
            {
                AnsiConsole.MarkupLine("[yellow]No products added for return[/]");
                System.Threading.Thread.Sleep(2000);
                return;
            }

            string reason = AnsiConsole.Ask<string>("Return reason:");
            string processedBy = userService.GetCurrentUser().FullName;

            Return newReturn = returnService.CreateReturn(orderId, reason, processedBy, returnItems);

            AnsiConsole.MarkupLine($"[green]Return #{newReturn.Id} created successfully![/]");
            AnsiConsole.MarkupLine($"[yellow]Refund amount: {newReturn.TotalRefund:F2}[/]");

            SaveData();

            AnsiConsole.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        private void ShowAllReturns()
        {
            var returns = returnService.GetAllReturns();
            if (returns.Count == 0)
            {
                AnsiConsole.MarkupLine("[yellow]No returns found[/]");
            }
            else
            {
                var table = new Table();
                table.AddColumn("ID");
                table.AddColumn("Order ID");
                table.AddColumn("Customer");
                table.AddColumn("Date");
                table.AddColumn("Refund");
                table.AddColumn("Reason");

                foreach (var ret in returns)
                {
                    table.AddRow(
                        ret.Id.ToString(),
                        ret.OrderId.ToString(),
                        ret.CustomerName,
                        ret.ReturnDate.ToString("dd/MM/yyyy HH:mm"),
                        ret.TotalRefund.ToString("F2"),
                        ret.Reason
                    );
                }

                AnsiConsole.Write(table);
            }

            AnsiConsole.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        private void SearchCustomerReturns()
        {
            string customerName = AnsiConsole.Ask<string>("Customer Name:");
            var returns = returnService.GetReturnsByCustomer(customerName);

            if (returns.Count == 0)
            {
                AnsiConsole.MarkupLine("[yellow]No returns found for this customer[/]");
            }
            else
            {
                var table = new Table();
                table.AddColumn("ID");
                table.AddColumn("Order ID");
                table.AddColumn("Date");
                table.AddColumn("Refund");
                table.AddColumn("Reason");

                decimal totalRefunds = 0;
                foreach (var ret in returns)
                {
                    table.AddRow(
                        ret.Id.ToString(),
                        ret.OrderId.ToString(),
                        ret.ReturnDate.ToString("dd/MM/yyyy"),
                        ret.TotalRefund.ToString("F2"),
                        ret.Reason
                    );
                    totalRefunds += ret.TotalRefund;
                }

                AnsiConsole.Write(table);
                AnsiConsole.MarkupLine($"\n[bold]Total Refunded: {totalRefunds:F2}[/]");
            }

            AnsiConsole.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        private void ShowReports()
        {
            while (true)
            {
                Console.Clear();
                AnsiConsole.Write(new Spectre.Console.Rule("[blue]Reports[/]").RuleStyle("blue"));
                AnsiConsole.WriteLine();

                var choice = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .AddChoices(new[] {
                            "1. Monthly Sales Report",
                            "2. Customer Invoices",
                            "3. Inventory Report",
                            "4. Back"
                        })
                );

                try
                {
                    switch (choice[0])
                    {
                        case '1': ShowMonthlyReport(); break;
                        case '2': ShowCustomerReport(); break;
                        case '3': ShowInventoryReport(); break;
                        case '4': return;
                    }
                }
                catch (Exception ex)
                {
                    AnsiConsole.MarkupLine($"[red]Error: {ex.Message}[/]");
                    AnsiConsole.WriteLine("Press any key to continue...");
                    Console.ReadKey();
                }
            }
        }

        private void ShowMonthlyReport()
        {
            int year = AnsiConsole.Ask<int>("Year:");
            int month = AnsiConsole.Ask<int>("Month (1-12):");
            string report = reportService.GenerateMonthlyReport(year, month);

            Console.Clear();
            AnsiConsole.Write(new Panel(report)
            {
                Border = BoxBorder.Rounded,
                BorderStyle = new Style(Color.Cyan)
            });

            AnsiConsole.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        private void ShowCustomerReport()
        {
            string customerName = AnsiConsole.Ask<string>("Customer Name:");

            string report = reportService.GenerateCustomerReport(customerName);

            Console.Clear();
            AnsiConsole.Write(new Panel(report)
            {
                Border = BoxBorder.Rounded,
                BorderStyle = new Style(Color.Yellow)
            });

            AnsiConsole.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        private void ShowInventoryReport()
        {
            var products = productService.GetAllProducts();
            var categories = categoryService.GetAllCategories();

            string report = reportService.GenerateInventoryReport(products, categories);

            Console.Clear();
            AnsiConsole.Write(new Panel(report)
            {
                Border = BoxBorder.Rounded,
                BorderStyle = new Style(Color.Green)
            });

            AnsiConsole.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        private void ManageUsers()
        {
            while (true)
            {
                Console.Clear();
                AnsiConsole.Write(new Spectre.Console.Rule("[red]User Management[/]").RuleStyle("red"));
                AnsiConsole.WriteLine();

                var choice = AnsiConsole.Prompt(
                    new SelectionPrompt<string>()
                        .AddChoices(new[] {
                            "1. View All Users",
                            "2. Add New User",
                            "3. Update User",
                            "4. Delete User",
                            "5. Back"
                        })
                );

                try
                {
                    switch (choice[0])
                    {
                        case '1': ShowUsers(); break;
                        case '2': AddUser(); break;
                        case '3': UpdateUser(); break;
                        case '4': DeleteUser(); break;
                        case '5':
                            SaveData();
                            return;
                    }
                }
                catch (Exception ex)
                {
                    AnsiConsole.MarkupLine($"[red]Error: {ex.Message}[/]");
                    AnsiConsole.WriteLine("Press any key to continue...");
                    Console.ReadKey();
                }
            }
        }

        private void ShowUsers()
        {
            var users = userService.GetAllUsers();

            var table = new Table();
            table.AddColumn("ID");
            table.AddColumn("Username");
            table.AddColumn("Full Name");
            table.AddColumn("Role");

            foreach (var user in users)
            {
                string role = user.Role == UserRole.Admin ? "Admin" : "Employee";
                table.AddRow(
                    user.Id.ToString(),
                    user.Username,
                    user.FullName,
                    role
                );
            }

            AnsiConsole.Write(table);
            AnsiConsole.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }

        private void AddUser()
        {
            AnsiConsole.WriteLine();
            string username = AnsiConsole.Ask<string>("Username:");
            string password = AnsiConsole.Prompt(
                new TextPrompt<string>("Password:")
                    .Secret()
            );
            string fullName = AnsiConsole.Ask<string>("Full Name:");

            string roleChoice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Role:")
                    .AddChoices(new[] { "Admin", "Employee" })
            );

            UserRole role = roleChoice == "Admin" ? UserRole.Admin : UserRole.Employee;

            userService.AddUser(username, password, fullName, role);
            AnsiConsole.MarkupLine("[green]User added successfully![/]");
            System.Threading.Thread.Sleep(1000);
        }

        private void UpdateUser()
        {
            ShowUsers();

            int id = AnsiConsole.Ask<int>("User ID:");
            string username = AnsiConsole.Ask<string>("New Username:");

            bool changePassword = AnsiConsole.Confirm("Change password?");
            string password = "";
            if (changePassword)
            {
                password = AnsiConsole.Prompt(
                    new TextPrompt<string>("New Password:")
                        .Secret()
                );
            }

            string fullName = AnsiConsole.Ask<string>("Full Name:");

            string roleChoice = AnsiConsole.Prompt(
                new SelectionPrompt<string>()
                    .Title("Role:")
                    .AddChoices(new[] { "Admin", "Employee" })
            );

            UserRole role = roleChoice == "Admin" ? UserRole.Admin : UserRole.Employee;

            userService.UpdateUser(id, username, password, fullName, role);
            AnsiConsole.MarkupLine("[green]User updated successfully![/]");
            System.Threading.Thread.Sleep(1000);
        }

        private void DeleteUser()
        {
            ShowUsers();

            int id = AnsiConsole.Ask<int>("User ID to delete:");

            if (AnsiConsole.Confirm("Are you sure?"))
            {
                userService.DeleteUser(id);
                AnsiConsole.MarkupLine("[green]User deleted successfully![/]");
                System.Threading.Thread.Sleep(1000);
            }
        }
    }
}
