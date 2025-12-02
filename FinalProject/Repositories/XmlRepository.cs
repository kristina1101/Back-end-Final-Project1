using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using FinalProject.Models;

namespace FinalProject.Repositories
{
    public class XmlRepository
    {
        private readonly string _path;

        public XmlRepository(string path)
        {
            _path = path;
            Ensure();
        }

        // Ensure XML file exists
        private void Ensure()
        {
            if (!File.Exists(_path))
            {
                var doc = new XDocument(new XElement("Players"));
                doc.Save(_path);
            }
        }

        // Save or update score for a player
        public void SaveOrUpdate(string name, int score)
        {
            var doc = XDocument.Load(_path);
            var root = doc.Element("Players");

            var node = root.Elements("Player")
                           .FirstOrDefault(p => (string)p.Element("Name") == name);

            if (node == null)
            {
                // new player
                root.Add(new XElement("Player",
                    new XElement("Name", name),
                    new XElement("HighScore", score),
                    new XElement("LastPlayed", DateTime.UtcNow.ToString("o"))
                ));
            }
            else
            {
                int prev = int.TryParse(node.Element("HighScore")?.Value, out var p) ? p : 0;
                if (score > prev)
                    node.Element("HighScore").Value = score.ToString();

                node.Element("LastPlayed").Value = DateTime.UtcNow.ToString("o");
            }

            doc.Save(_path);
        }

        public List<GameRecord> GetTop(int n = 10)
        {
            var doc = XDocument.Load(_path);
            return doc.Element("Players")
                      .Elements("Player")
                      .Select(p => new GameRecord
                      {
                          Name = (string)p.Element("Name") ?? "Unknown",
                          HighScore = int.TryParse((string)p.Element("HighScore"), out var s) ? s : 0,
                          LastPlayed = DateTime.TryParse((string)p.Element("LastPlayed"), out var dt) ? dt : DateTime.MinValue
                      })
                      .OrderByDescending(x => x.HighScore)
                      .Take(n)
                      .ToList();
        }
    }
}
