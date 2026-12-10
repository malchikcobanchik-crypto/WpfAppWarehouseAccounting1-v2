using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using WpfAppWarehouseAccounting1.Data;
using WpfAppWarehouseAccounting1.Models;

namespace WpfAppWarehouseAccounting1.Services
{
    public class SqlDataService
    {
        public (int NextProductId, int NextOperationId) LoadIds()
        {
            using var context = new WarehouseDbContext();
            var settings = context.Settings.FirstOrDefault();
            if (settings == null)
            {
                settings = new IdSettings { Id = 1, NextProductId = 1, NextOperationId = 1 };
                context.Settings.Add(settings);
                context.SaveChanges();
            }
            return (settings.NextProductId, settings.NextOperationId);
        }

        public void SaveIds(int nextProductId, int nextOperationId)
        {
            try
            {
                using var context = new WarehouseDbContext();
                var settings = context.Settings.FirstOrDefault();
                if (settings == null)
                {
                    settings = new IdSettings { Id = 1 };
                    context.Settings.Add(settings);
                }
                settings.NextProductId = nextProductId;
                settings.NextOperationId = nextOperationId;
                context.SaveChanges();
            }
            catch (Exception ex)
            {
                ShowError("SaveIds", ex);
            }
        }

        public ObservableCollection<Product> LoadProducts()
        {
            using var context = new WarehouseDbContext();
            return new ObservableCollection<Product>(context.Products.ToList());
        }

        public void SaveProducts(ObservableCollection<Product> products)
        {
            try
            {
                using var context = new WarehouseDbContext();
                var existingProducts = context.Products.ToList();

                foreach (var product in products)
                {
                    var existing = existingProducts.FirstOrDefault(p => p.Id == product.Id);

                    if (existing != null)
                    {
                        existing.Name = product.Name;
                        existing.Category = product.Category;
                        existing.Price = product.Price;
                        existing.MinStock = product.MinStock;
                        existing.CurrentStock = product.CurrentStock;

                        context.Entry(existing).State = EntityState.Modified;
                    }
                    else
                    {
 
                        context.Products.Add(new Product
                        {
                            Id = product.Id,
                            Name = product.Name,
                            Category = product.Category,
                            Price = product.Price,
                            MinStock = product.MinStock,
                            CurrentStock = product.CurrentStock
                        });
                    }
                }
                foreach (var existing in existingProducts)
                {
                    if (!products.Any(p => p.Id == existing.Id))
                    {
                        context.Products.Remove(existing);
                    }
                }

                context.SaveChanges();
            }
            catch (Exception ex)
            {
                ShowError("SaveProducts", ex);
            }
        }

        public ObservableCollection<Operation> LoadOperations()
        {
            using var context = new WarehouseDbContext();
            return new ObservableCollection<Operation>(context.Operations.OrderBy(o => o.Date).ToList());
        }

        public void SaveOperations(ObservableCollection<Operation> operations)
        {
            try
            {
                using var context = new WarehouseDbContext();
                var existingOps = context.Operations.ToList();

                foreach (var op in operations)
                {
                    var existing = existingOps.FirstOrDefault(o => o.Id == op.Id);

                    if (existing != null)
                    {
                        existing.ProductId = op.ProductId;
                        existing.ProductName = op.ProductName;
                        existing.Type = op.Type;
                        existing.Quantity = op.Quantity;
                        existing.Date = op.Date;
                        existing.Comment = op.Comment;
                    }
                    else
                    {
                        context.Operations.Add(op);
                    }
                }

                foreach (var existing in existingOps)
                {
                    if (!operations.Any(o => o.Id == existing.Id))
                    {
                        context.Operations.Remove(existing);
                    }
                }

                context.SaveChanges();
            }
            catch (Exception ex)
            {
                ShowError("SaveOperations", ex);
            }
        }

        public ObservableCollection<Category> LoadCategories()
        {
            using var context = new WarehouseDbContext();
            return new ObservableCollection<Category>(context.Categories.ToList());
        }

        public void SaveCategories(ObservableCollection<Category> categories)
        {
            try
            {
                using var context = new WarehouseDbContext();

                var existingCats = context.Categories.ToList();

                foreach (var cat in categories)
                {
                    var existing = existingCats.FirstOrDefault(c => c.Id == cat.Id);

                    if (existing != null)
                    {
                        existing.Name = cat.Name;
                    }
                    else
                    {
                        context.Categories.Add(cat);
                    }
                }

                foreach (var existing in existingCats)
                {
                    if (!categories.Any(c => c.Id == existing.Id))
                    {
                        context.Categories.Remove(existing);
                    }
                }

                context.SaveChanges();
            }
            catch (Exception ex)
            {
                ShowError("SaveCategories", ex);
            }
        }

        public ObservableCollection<PcBuild> LoadBuilds()
        {
            using var context = new WarehouseDbContext();
            return new ObservableCollection<PcBuild>(context.Builds.ToList());
        }

        public void SaveBuilds(ObservableCollection<PcBuild> builds)
        {
            try
            {
                using var context = new WarehouseDbContext();

                var existingBuilds = context.Builds.ToList();

                foreach (var build in builds)
                {
                    var existing = existingBuilds.FirstOrDefault(b => b.Id == build.Id);

                    if (existing != null)
                    {
                        existing.Name = build.Name;
                        existing.CreatedDate = build.CreatedDate;
                        existing.TotalPrice = build.TotalPrice;
                        existing.ClientPrice = build.ClientPrice;
                        existing.ComponentsJson = build.ComponentsJson;
                    }
                    else
                    {
                        context.Builds.Add(build);
                    }
                }

                foreach (var existing in existingBuilds)
                {
                    if (!builds.Any(b => b.Id == existing.Id))
                    {
                        context.Builds.Remove(existing);
                    }
                }

                context.SaveChanges();
            }
            catch (Exception ex)
            {
                ShowError("SaveBuilds", ex);
            }
        }

        public void SaveBuild(PcBuild newBuild)
        {
            try
            {
                using var context = new WarehouseDbContext();
                if (newBuild.Id == 0)
                {
                    var maxId = context.Builds.Count() > 0 ? context.Builds.Max(b => b.Id) : 0;
                    newBuild.Id = maxId + 1;
                    context.Builds.Add(newBuild);
                }
                else
                {
                    var existing = context.Builds.FirstOrDefault(b => b.Id == newBuild.Id);
                    if (existing != null)
                    {
                        context.Entry(existing).CurrentValues.SetValues(newBuild);
                    }
                    else
                    {
                        context.Builds.Add(newBuild);
                    }
                }
                context.SaveChanges();
            }
            catch (Exception ex)
            {
                ShowError("SaveBuild", ex);
            }
        }

        public void DeleteBuild(int buildId)
        {
            try
            {
                using var context = new WarehouseDbContext();
                var build = context.Builds.FirstOrDefault(b => b.Id == buildId);
                if (build != null)
                {
                    context.Builds.Remove(build);
                    context.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                ShowError("DeleteBuild", ex);
            }
        }

        private void ShowError(string methodName, Exception ex)
        {
            string errorMsg = $"Ошибка в {methodName}:\n{ex.Message}\n\n";

            if (ex.InnerException != null)
            {
                errorMsg += $"Внутренняя ошибка:\n{ex.InnerException.Message}\n\n";

                if (ex.InnerException.InnerException != null)
                {
                    errorMsg += $"Детали:\n{ex.InnerException.InnerException.Message}\n";
                }
            }

            MessageBox.Show(errorMsg, "Ошибка сохранения",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}