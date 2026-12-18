using System;
using System.Collections.Generic;
using UnityEngine;
using WKMultiSession.Core;

namespace WKMultiSession.Utilities;

public static class GameObjectExtension
{
    extension(GameObject gameObject)
    {
        public RectTransform RectTransform
        {
            get
            {
                if (gameObject.transform is RectTransform transform)
                    return transform;
                return gameObject.AddComponent<RectTransform>();
            }
        }

        public GameObject Search(string search)
        {
            if(!gameObject) return null;
            if (string.IsNullOrEmpty(search)) return null;

            Queue<string> path = new Queue<string>(search.Split('/', StringSplitOptions.RemoveEmptyEntries));
            Transform searched = gameObject.transform;
            while (path.Count > 0)
            {
                string current = path.Dequeue();

                bool found = false;
                if (current.Equals("..") && searched.parent)
                {
                    found = true;
                    searched = searched.parent;
                }
                else
                {
                    for (int i = 0; i < searched.childCount; i++)
                    {
                        var child = searched.GetChild(i);
                        if (!current.Equals(child.gameObject.name)) continue;
                
                        searched = child;
                        found = true;
                        break;
                    }
                }

                if (!found)
                {
                    ModLogger.Error($"Object at \"{search}\" not found");
                    return null;
                }
            }

            return searched.gameObject;
        }
    }

    extension(Transform transform)
    {
        public GameObject Search(string search)
        {
            if(!transform) return null;
            return transform.gameObject.Search(search);
        }
    }

    extension(Component component)
    {
        public RectTransform RectTransform => component.gameObject.RectTransform;
    }
}