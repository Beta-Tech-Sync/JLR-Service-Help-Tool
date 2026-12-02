using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Wox.Plugin;

namespace PowerToys.MauiComponentPlugin
{
    public class MauiComponentPlugin : IPlugin
    {
        public string Name => "MAUI Components";
        public string Description => "Search and launch MAUI app components and pages";

        private List<ComponentItem> _components = new();
        private string _projectPath;

        public List<Result> Query(Query query)
        {
            var results = new List<Result>();
            var searchTerm = query.Search.ToLower();

            foreach (var component in _components)
            {
                if (component.Name.ToLower().Contains(searchTerm) || 
                    component.Type.ToLower().Contains(searchTerm))
                {
                    results.Add(new Result
                    {
                        Title = component.Name,
                        SubTitle = $"{component.Type} • {component.FilePath}",
                        IcoPath = GetIconPath(component.Type),
                        Action = _ => OpenComponent(component)
                    });
                }
            }

            return results.OrderBy(r => r.Title).ToList();
        }

        public void Init(PluginInitContext context)
        {
            _projectPath = FindProjectRoot();
            LoadComponents();
        }

        private void LoadComponents()
        {
            _components.Clear();

            if (!Directory.Exists(_projectPath))
                return;

            // Load XAML pages
            LoadXamlPages();

            // Load XAML resources
            LoadXamlResources();

            // Load Views
            LoadViews();
        }

        private void LoadXamlPages()
        {
            var xamlFiles = Directory.GetFiles(_projectPath, "*.xaml", SearchOption.AllDirectories);

            foreach (var xamlFile in xamlFiles)
            {
                try
                {
                    var doc = XDocument.Load(xamlFile);
                    var root = doc.Root;

                    if (root?.Attribute("x")?.Value.Contains("Class") == true)
                    {
                        var className = root.Attribute("x")?.Value ?? "Unknown";
                        var fileName = Path.GetFileName(xamlFile);

                        _components.Add(new ComponentItem
                        {
                            Name = fileName,
                            Type = "Page",
                            FilePath = xamlFile,
                            ClassName = className
                        });
                    }
                }
                catch { /* Skip malformed XAML */ }
            }
        }

        private void LoadXamlResources()
        {
            var appXaml = Path.Combine(_projectPath, "App.xaml");
            if (File.Exists(appXaml))
            {
                try
                {
                    var doc = XDocument.Load(appXaml);
                    var resources = doc.Descendants()
                        .Where(e => e.Name.LocalName == "Color" || 
                                   e.Name.LocalName == "Style")
                        .ToList();

                    foreach (var resource in resources)
                    {
                        var key = resource.Attribute("x")?.Value ?? "Unknown";
                        _components.Add(new ComponentItem
                        {
                            Name = key,
                            Type = resource.Name.LocalName,
                            FilePath = appXaml,
                            ClassName = resource.ToString()
                        });
                    }
                }
                catch { /* Skip malformed XAML */ }
            }
        }

        private void LoadViews()
        {
            var viewsDir = Path.Combine(_projectPath, "Views");
            if (Directory.Exists(viewsDir))
            {
                var viewFiles = Directory.GetFiles(viewsDir, "*.xaml.cs", SearchOption.AllDirectories);
                foreach (var viewFile in viewFiles)
                {
                    var fileName = Path.GetFileNameWithoutExtension(Path.GetFileNameWithoutExtension(viewFile));
                    _components.Add(new ComponentItem
                    {
                        Name = fileName,
                        Type = "View",
                        FilePath = viewFile,
                        ClassName = fileName
                    });
                }
            }
        }

        private string FindProjectRoot()
        {
            var currentDir = Environment.CurrentDirectory;
            while (currentDir != null && !Directory.Exists(Path.Combine(currentDir, "Views")))
            {
                currentDir = Directory.GetParent(currentDir)?.FullName;
            }
            return currentDir ?? Environment.CurrentDirectory;
        }

        private string GetIconPath(string type)
        {
            return type switch
            {
                "Page" => "page.png",
                "View" => "view.png",
                "Color" => "color.png",
                "Style" => "style.png",
                _ => "component.png"
            };
        }

        private bool OpenComponent(ComponentItem component)
        {
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = component.FilePath,
                    UseShellExecute = true
                });
                return true;
            }
            catch
            {
                return false;
            }
        }

        private class ComponentItem
        {
            public string Name { get; set; }
            public string Type { get; set; }
            public string FilePath { get; set; }
            public string ClassName { get; set; }
        }
    }
}
