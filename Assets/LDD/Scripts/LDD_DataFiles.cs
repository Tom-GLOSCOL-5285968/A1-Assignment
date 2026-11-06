using System;
using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;
using MessagePack;
using System.Xml;
using static Connectivity;
using System.IO;
using Sirenix.Utilities.Editor;
using System.Xml.Linq;
using FileFormatWavefront.Model;
using FileFormatWavefront;
using System.Linq;
using Unity.VisualScripting;
using System.Threading.Tasks;
using Unity.Collections;
using UnityEngine.Rendering;
using System.Collections.Specialized;

public class LDD_DataFiles
{
    public static void Test()
    {

    }

    public static void LoadData(string folder, ref Dictionary<int, PieceData> pieces)
    {
        string[] files = Directory.GetFiles(folder, "*.xml");
        foreach (string xmlfile in files)
        {
            Debug.Log("Parsing: " + Path.GetFileNameWithoutExtension(xmlfile));

            XDocument doc = XDocument.Load(xmlfile);
            META meta = new META();
            var annotations = doc.Root.Element("Annotations");
            foreach (var attr in annotations.Elements("Annotation").Attributes())
            {
                var field = typeof(META).GetField(attr.Name.LocalName);
                if (field != null) { field.SetValue(meta, attr.Value); }
            }

            List<BaseConnection> connections = new List<BaseConnection>();

            var connectionsEle = doc.Root.Element("Connectivity");
            if(connectionsEle != null)
            {
                foreach (var node in connectionsEle.Elements())
                {
                    BaseConnection connection = null;

                    switch (node.Name.LocalName)
                    {
                        case "Axel":
                        {
                            connection = new Axel()
                            {
                                angle = (float?)node.Attribute("angle") ?? 0f,
                                endCapped = (int?)node.Attribute("endCapped") ?? 0,
                                grabbing = (int?)node.Attribute("grabbing") ?? 0,
                                length = (float?)node.Attribute("length") ?? 0f,
                                requireGrabbing = (int?)node.Attribute("requireGrabbing") ?? 0,
                                startCapped = (int?)node.Attribute("startCapped") ?? 0,
                            };
                            break;
                        }
                        case "Ball":
                        {
                            connection = new Ball()
                            {
                                angle = (float?)node.Attribute("angle") ?? 0f,
                            };
                            break;
                        }
                        case "Custom2DField":
                        {
                                string innerText = node.Value;
                                innerText =  string.Join("\n", innerText.Split('\n').Select(l => l.Trim()).Where(l => !string.IsNullOrWhiteSpace(l)));
                                //Debug.Log("INNERTEXT=" + innerText);

                                List<List<(int type, int rotation, int variant)>> field = new List<List<(int type, int rotation, int variant)>>();
                                string[] lines = innerText.Split("\n");

                                for (int i = 0; i < lines.Length; i++)
                                {
                                    string line = lines[i];
                                    string[] groups = line.Split(',');
                                    for (int j = 0; j < groups.Length; j++)
                                    {
                                        int type = -1;
                                        int rotation = -1;
                                        int variant = -1;

                                        string[] group = groups[j].Split(':');
                                        if(string.IsNullOrWhiteSpace(group[0])) { continue; }
                                        //Debug.Log(string.Join(',', group) + " GROUPLENGTH=" + group.Length);
                                        //Debug.Log(string.Join(',', groups));
                                        if(group.Length >= 1) { type = Int32.Parse(group[0]); }
                                        if(group.Length >= 2) { rotation = Int32.Parse(group[1]); }
                                        if(group.Length >= 3) { variant = Int32.Parse(group[2]); }

                                        while (field.Count <= j) { field.Add(new List<(int, int, int)>()); }
                                        while (field[j].Count <= i) { field[j].Add((-1, -1, -1)); }
                                        field[j][i] = (type, rotation, variant);
                                    }
                                }

                                connection = new Custom2DField()
                                {
                                    angle = (float?)node.Attribute("angle") ?? 0f,
                                    height = (float?)node.Attribute("height") ?? 0f,
                                    width = (float?)node.Attribute("width") ?? 0f,
                                    field = field,
                                };
                                break;
                        }
                        case "Fixed":
                        {
                            connection = new Fixed()
                            {
                                angle = (float?)node.Attribute("angle") ?? 0f,
                                axes = (int?)node.Attribute("axes") ?? 0,
                                tag = (string)node.Attribute("tag") ?? "",
                            };
                            break;
                        }
                        case "Gear":
                        {
                            connection = new Gear()
                            {
                                angle = (float?)node.Attribute("angle") ?? 0f,
                                radius = (float?)node.Attribute("radius") ?? 0f,
                                toothCount = (int?)node.Attribute("toothCount") ?? 0,
                            };
                            break;
                        }
                        case "Hinge":
                        {
                            connection = new Hinge()
                            {
                                angle = (float?)node.Attribute("angle") ?? 0f,
                                FlipLimMax = (float?)node.Attribute("FlipLimMax") ?? 0f,
                                FlipLimMin = (float?)node.Attribute("FlipLimMin") ?? 0f,
                                LimMax = (float?)node.Attribute("LimMax") ?? 0f,
                                LimMin = (float?)node.Attribute("LimMin") ?? 0f,
                                oriented = (int?)node.Attribute("oriented") ?? 0,
                                tag = (string)node.Attribute("tag") ?? "",
                            };

                            break;
                        }
                        case "Rail":
                        {
                            connection = new Rail()
                            {
                                angle = (float?)node.Attribute("angle") ?? 0f,
                                length = (float?)node.Attribute("length") ?? 0f,
                            };
                            break;
                        }
                        case "Slider":
                        {
                            string spingArray = (string)node.Attribute("spring") ?? "";
                            List<float> springFloatArray = new List<float>();
                            foreach(string element in spingArray.Split(',')) { if(float.TryParse(element, out float result)) { springFloatArray.Add(result); } }

                            connection = new Slider()
                            {
                                angle = (float?)node.Attribute("angle") ?? 0f,
                                cylindrical = (int?)node.Attribute("cylindrical") ?? 0,
                                endCapped = (int?)node.Attribute("endCapped") ?? 0,
                                length = (float?)node.Attribute("length") ?? 0f,
                                spring = springFloatArray.ToArray(),
                                startCapped = (int?)node.Attribute("startCapped") ?? 0,
                                tag = (string)node.Attribute("tag") ?? "",
                            };
                            break;
                        }
                    }

                    if(connection == null) { continue; }

                    connection.type = (int?)node.Attribute("type") ?? 0;
                    connection.a = new Vector3((float?)node.Attribute("ax") ?? 0f, (float?)node.Attribute("ay") ?? 0f, (float?)node.Attribute("az") ?? 0f);
                    connection.t = new Vector3((float?)node.Attribute("tx") ?? 0f, (float?)node.Attribute("ty") ?? 0f, (float?)node.Attribute("tz") ?? 0f);

                    connections.Add(connection);
                }
            }

            List<CollisionShape> colliders = new List<CollisionShape>();

            var collidersEle = doc.Root.Element("Collision");
            //Debug.Log("collidersEle: " + collidersEle);
            if (collidersEle != null)
            {
                foreach (var node in collidersEle.Elements())
                {
                    CollisionShape collider = null;

                    //Debug.Log(node.Name.LocalName);

                    switch (node.Name.LocalName)
                    {
                        case "Box":
                        {
                            collider = new BoxCollisionShape()
                            {
                                scale = new Vector3((float?)node.Attribute("sX") ?? 0f, (float?)node.Attribute("sY") ?? 0f, (float?)node.Attribute("sZ") ?? 0f),
                            };
                            break;
                        }
                        case "Sphere":
                        {
                            collider = new SphereCollisionShape()
                            {
                                radius = (float?)node.Attribute("radius") ?? 0f
                            };

                            break;
                        }
                    }

                    //Debug.Log("collider: " + collider);
                    
                    if(collider == null) { continue; }

                    

                    collider.angle = (float?)node.Attribute("angle") ?? 0f;
                    collider.a = new Vector3((float?)node.Attribute("ax") ?? 0f, (float?)node.Attribute("ay") ?? 0f, (float?)node.Attribute("az") ?? 0f);
                    collider.t = new Vector3((float?)node.Attribute("tx") ?? 0f, (float?)node.Attribute("ty") ?? 0f, (float?)node.Attribute("tz") ?? 0f);

                    colliders.Add(collider);
                }
            }
            


            Mesh mesh = LoadMeshFromFile(Path.ChangeExtension(xmlfile, ".g.obj"));
            Texture2D tex = new Texture2D(2, 2);
            tex.LoadImage(File.ReadAllBytes(Path.ChangeExtension(xmlfile, ".g.png")));

            pieces.Add(Int32.Parse(Path.GetFileNameWithoutExtension(xmlfile)), new PieceData()
            {
                mesh = mesh,
                meta = meta,
                connections = connections,
                thumbnail = tex,
                collisionShapes = colliders
            });
        }

        Debug.Log("Load Data from Folder");
    }


    
    
    
    public static void LoadDataFromFile(string file, ref Dictionary<int, PieceData> pieces)
    {
        System.Diagnostics.Stopwatch timer = System.Diagnostics.Stopwatch.StartNew();

        MemoryStream stream = new MemoryStream(File.ReadAllBytes(file));
        BinaryReader reader = new BinaryReader(stream);

        byte[] headerBytes = reader.ReadBytes(3);
        //Debug.Log(string.Join(' ', headerBytes));

        if (!(headerBytes[0] == 0xFF && headerBytes[1] == 0x6A && headerBytes[2] == 0x1F)) { Debug.Log("WRONG FILE HEADER"); return; }

        pieces.Clear();

        int pieceCount = reader.ReadInt32();
        for (int pieceIndex = 0; pieceIndex < pieceCount; pieceIndex++)
        {
            int keyValue = Int32.Parse(reader.ReadString());

            // Mesh
            Mesh pieceMesh = new Mesh() { name = keyValue.ToString() };

            int vertsLength = reader.ReadInt32();
            List<Vector3> vertices = new List<Vector3>();
            for (int i = 0; i < vertsLength; i++)
            {
                vertices.Add(new Vector3(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle()));
            }

            int normLength = reader.ReadInt32();
            List<Vector3> normals = new List<Vector3>();
            for (int i = 0; i < normLength; i++)
            {
                normals.Add(new Vector3(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle()));
            }

            pieceMesh.vertices = vertices.ToArray();
            pieceMesh.normals = normals.ToArray();

            int subMeshCount = reader.ReadInt32();
            pieceMesh.subMeshCount = subMeshCount;

            
            for (int triGroup = 0; triGroup < subMeshCount; triGroup++)
            {
                int trisLength = reader.ReadInt32();
                List<int> tris = new List<int>();
                for (int i = 0; i < trisLength; i++) { tris.Add(reader.ReadInt32()); }

                pieceMesh.SetTriangles(tris.ToArray(), triGroup);
            }
            

            /*
            for (int triGroup = 0; triGroup < subMeshCount; triGroup++)
            {
                int trisLength = reader.ReadInt32();
                List<int> tris = new List<int>(trisLength);
                for (int i = 0; i < trisLength; i++) tris.Add(reader.ReadInt32());

                // Only try to correct winding if per-vertex normals exist and tris are valid triangles.
                if (vertices.Count > 0 && normals.Count == vertices.Count && tris.Count % 3 == 0)
                {
                    for (int t = 0; t < tris.Count; t += 3)
                    {
                        int i0 = tris[t], i1 = tris[t + 1], i2 = tris[t + 2];

                        // safety bounds check
                        if (i0 < 0 || i1 < 0 || i2 < 0 || i0 >= vertices.Count || i1 >= vertices.Count || i2 >= vertices.Count)
                            continue;

                        Vector3 v0 = vertices[i0], v1 = vertices[i1], v2 = vertices[i2];
                        Vector3 faceNormal = Vector3.Cross(v1 - v0, v2 - v0);
                        Vector3 avgVertexNormal = (normals[i0] + normals[i1] + normals[i2]) * (1f / 3f);

                        float faceLen = faceNormal.magnitude;
                        float avgLen = avgVertexNormal.magnitude;

                        const float EPS = 1e-5f;
                        if (faceLen < EPS || avgLen < EPS) continue;

                        Vector3 fn = faceNormal / faceLen;
                        Vector3 vn = avgVertexNormal / avgLen;

                        if (Vector3.Dot(fn, vn) < 0f)
                        {
                            // flip winding
                            int tmp = tris[t + 1];
                            tris[t + 1] = tris[t + 2];
                            tris[t + 2] = tmp;
                        }
                    }
                }

                pieceMesh.SetTriangles(tris.ToArray(), triGroup);
            }
            */

            //Meta
            META meta = new META();
            meta.aliases = reader.ReadString();
            meta.designname = reader.ReadString();
            meta.maingroupid = reader.ReadString();
            meta.maingroupname = reader.ReadString();
            meta.platformid = reader.ReadString();
            meta.platformname = reader.ReadString();
            meta.version = reader.ReadString();
            meta.length = reader.ReadString();
            meta.holes = reader.ReadString();

            //Connections
            int connectionsLength = reader.ReadInt32();
            byte[] connectionsData = reader.ReadBytes(connectionsLength);
            List<BaseConnection> connections = MessagePackSerializer.Deserialize<List<BaseConnection>>(connectionsData);//MemoryPackSerializer.Deserialize<List<BaseConnection>>(connectionsData);

            //Collision Data
            int collisionsLength = reader.ReadInt32();
            byte[] collisionsData = reader.ReadBytes(collisionsLength);
            List<CollisionShape> collisions = MessagePackSerializer.Deserialize<List<CollisionShape>>(collisionsData);

            //Thumbnail
            int thumbLength = reader.ReadInt32();
            byte[] pngData = reader.ReadBytes(thumbLength);
            Texture2D thumb = new Texture2D(2, 2);
            thumb.LoadImage(pngData);

            Mesh collisionMesh = LoadMeshFromCollisionShapes(collisions);

            pieces.Add(keyValue, new PieceData()
            {
                mesh = pieceMesh,
                meta = meta,
                connections = connections,
                collisionShapes = collisions,
                collisionMesh = collisionMesh,
                thumbnail = thumb,
                min = pieceMesh.bounds.min,
                max = pieceMesh.bounds.max 
            });
        }

        timer.Stop();
        

        Debug.Log($"Loaded Pieces in {timer.Elapsed.Seconds}s {timer.Elapsed.Milliseconds}ms");
    }

    public static void SaveData(string file, ref Dictionary<int, PieceData> pieces)
    {
        MemoryStream stream = new MemoryStream();
        BinaryWriter writer = new BinaryWriter(stream);

        Dictionary<int, PieceData> piecesSlice = new Dictionary<int, PieceData>(pieces);
        //for (int i = 0; i < 10; i++) { piecesSlice.Add(pieces.Keys.ToArray()[i], pieces.Values.ToArray()[i]); }

        writer.Write(new byte[] { 0xFF, 0x6A, 0x1F }); // Custom File Header
        writer.Write((int)piecesSlice.Count);

        foreach(KeyValuePair<int, PieceData> kvp in piecesSlice)
        {
            PieceData piece = kvp.Value;

            //writer.Write(new byte[] { 0x93, 0xA7, 0x03, 0x51, 0x35, 0xED }); // New Piece Offset
            writer.Write(kvp.Key.ToString());

            //Mesh

            //Vertices
            writer.Write((int)piece.mesh.vertices.Length);
            for (int i = 0; i < piece.mesh.vertices.Length; i++) {
                writer.Write(piece.mesh.vertices[i].x); writer.Write(piece.mesh.vertices[i].y); writer.Write(piece.mesh.vertices[i].z); 
            }

            //Normals
            writer.Write((int)piece.mesh.normals.Length);
            for (int i = 0; i < piece.mesh.normals.Length; i++) {
                writer.Write(piece.mesh.normals[i].x); writer.Write(piece.mesh.normals[i].y); writer.Write(piece.mesh.normals[i].z); 
            }

            //Triangles
            writer.Write((int)piece.mesh.subMeshCount);
            for (int triGroup = 0; triGroup < piece.mesh.subMeshCount; triGroup++)
            {
                int[] tris = piece.mesh.GetTriangles(triGroup);
                writer.Write(tris.Length);
                for (int i = 0; i < tris.Length; i++) { writer.Write(tris[i]); }
            }

            //Meta
            writer.Write(piece.meta.aliases);
            writer.Write(piece.meta.designname);
            writer.Write(piece.meta.maingroupid);
            writer.Write(piece.meta.maingroupname);
            writer.Write(piece.meta.platformid);
            writer.Write(piece.meta.platformname);
            writer.Write(piece.meta.version);
            writer.Write(piece.meta.length);
            writer.Write(piece.meta.holes);

            //Connections
            byte[] connectionsData = MessagePackSerializer.Serialize(piece.connections);//MemoryPackSerializer.Serialize(piece.connections);
            writer.Write(connectionsData.Length);
            writer.Write(connectionsData);

            //Collisions
            byte[] collisionsData = MessagePackSerializer.Serialize(piece.collisionShapes);
            writer.Write(collisionsData.Length);
            writer.Write(collisionsData);

            //Thumbnail
            // Resize the Thumbnail before writing
            Texture2D resizedThumb = ResizeTexture(piece.thumbnail, 125, 125);
            byte[] pngData = resizedThumb.EncodeToPNG();
            writer.Write(pngData.Length);
            writer.Write(pngData);
        }

        File.WriteAllBytes(file, stream.ToArray());

        Debug.Log("Saved Data to File");
    }
    

    // UTIL

    public static Texture2D ResizeTexture(Texture2D source, int width, int height)
    {
        RenderTexture rt = RenderTexture.GetTemporary(width, height);
        RenderTexture previous = RenderTexture.active;

        Graphics.Blit(source, rt);
        RenderTexture.active = rt;

        Texture2D result = new Texture2D(width, height, source.format, false);
        result.ReadPixels(new Rect(0, 0, width, height), 0, 0);
        result.Apply();

        RenderTexture.active = previous;
        RenderTexture.ReleaseTemporary(rt);

        return result;
    }

    public static Mesh LoadMeshFromFile(string objFile)
    {
        //Mesh newMesh = Mesh.
        Scene result = FileFormatObj.Load(objFile, false).Model;
        Mesh newMesh = new Mesh();

        bool recalcNormals = false;

        newMesh.SetVertices(result.Vertices.Select(v => new Vector3(v.x, v.y, v.z)).ToList());

        if (result.Normals != null && result.Normals.Count > 0)
        {
            
            newMesh.SetNormals(result.Normals.Select(n => new Vector3(n.x, n.y, n.z)).ToList());
            if(newMesh.normals.Length == 0)
            {
                Debug.LogWarning("Normals BAD, RECALCULATING");
                recalcNormals = true;
            }
                
            
            
        }

        List<List<int>> triangles = new List<List<int>>();

        // Process ungrouped faces
        foreach (var face in result.UngroupedFaces)
        {
            //triangles.AddRange(face.Indices.Select(index => index.vertex)); // Convert 1-based to 0-based index
            if(triangles.Count == 0) { triangles.Add(new List<int>()); }
            triangles[0].AddRange(face.Indices.Select(index => index.vertex));
        }

        // Process grouped faces
        foreach (var group in result.Groups)
        {
            List<int> groupTris = new List<int>();

            foreach (var face in group.Faces)
            {
                groupTris.AddRange(face.Indices.Select(index => index.vertex)); // Convert 1-based to 0-based index
            }

            if (groupTris.Count != 0) { triangles.Add(groupTris); }
        }

        //Debug.Log("Vertices Length: " + result.Vertices.Count + " ||||||||| " + string.Join(' ', triangles));

        //newMesh.SetTriangles(triangles, 0);
        newMesh.subMeshCount = triangles.Count;
        for (int i = 0; i < triangles.Count; i++)
        {
            newMesh.SetTriangles(triangles[i], i);
        }

        if(recalcNormals) { newMesh.RecalculateNormals(); }

        return newMesh;
    }

    public static Mesh LoadMeshFromCollisionShapes(List<CollisionShape> collisionShapes)
    {
        BoxCollisionShape[] boxCollisions = collisionShapes.OfType<BoxCollisionShape>().ToArray();

        Vector3[] vertices = new Vector3[boxCollisions.Length * 8];
        int[] triangles = new int[boxCollisions.Length * 36];

        Vector3[] unitCube = new Vector3[8]
        {
            new Vector3(-0.5f, -0.5f, -0.5f),
            new Vector3( 0.5f, -0.5f, -0.5f),
            new Vector3( 0.5f,  0.5f, -0.5f),
            new Vector3(-0.5f,  0.5f, -0.5f),
            new Vector3(-0.5f, -0.5f,  0.5f),
            new Vector3( 0.5f, -0.5f,  0.5f),
            new Vector3( 0.5f,  0.5f,  0.5f),
            new Vector3(-0.5f,  0.5f,  0.5f)
        };

        int[] cubeTriangles = new int[36]
        {
            0, 2, 1, 0, 3, 2, // Front
            4, 5, 6, 4, 6, 7, // Back
            0, 1, 5, 0, 5, 4, // Bottom
            2, 3, 7, 2, 7, 6, // Top
            0, 4, 7, 0, 7, 3, // Left
            1, 2, 6, 1, 6, 5  // Right
        };

        // Build vertex array in local space
        for (int i = 0; i < boxCollisions.Length; i++)
        {
            BoxCollisionShape box = boxCollisions[i];
            Quaternion rotation = Quaternion.AngleAxis(box.angle, box.a);
            int vertOffset = i * 8;
            int triOffset = i * 36;

            // Transform vertices locally
            for (int v = 0; v < 8; v++)
            {
                Vector3 scaled = Vector3.Scale(unitCube[v], box.scale * 2);
                vertices[vertOffset + v] = (rotation * scaled) + box.t;
            }

            // Offset indices
            for (int t = 0; t < 36; t++)
            {
                triangles[triOffset + t] = vertOffset + cubeTriangles[t];
            }
        }

        if(collisionShapes.Count > boxCollisions.Length)
        {
            SphereCollisionShape[] sphereCollisions = collisionShapes.OfType<SphereCollisionShape>().ToArray();

            List<Vector3> verts = new List<Vector3>();
            List<int> tris = new List<int>();

            for (int s = 0; s < sphereCollisions.Length; s++)
            {
                SphereCollisionShape sph = sphereCollisions[s];
                int startIndex = verts.Count;
                int segs = LDD_Settings.instance.physicsMeshSegments;

                

                // Generate sphere vertices
                for (int r = 0; r <= segs; r++)
                {
                    float v = (float)r / segs;
                    float phi = v * Mathf.PI; // Latitude 0 to PI

                    for (int seg = 0; seg <= segs; seg++)
                    {
                        float u = (float)seg / segs;
                        float theta = u * (Mathf.PI * 2f); // Longitude 0 to 2PI

                        float x = Mathf.Sin(phi) * Mathf.Cos(theta);
                        float y = Mathf.Cos(phi);
                        float z = Mathf.Sin(phi) * Mathf.Sin(theta);

                        Vector3 localPoint = new Vector3(x, y, z) * sph.radius;
                        verts.Add(localPoint + (sph.t + (Quaternion.AngleAxis(sph.angle, sph.a) * Vector3.zero)));
                    }
                }

                // Generate sphere triangles
                for (int r = 0; r < segs; r++)
                {
                    for (int seg = 0; seg < segs; seg++)
                    {
                        int current = startIndex + (r * (segs + 1)) + seg;
                        int next = current + segs + 1;

                        current += boxCollisions.Length * 8;
                        next += boxCollisions.Length * 8;

                        tris.Add(current);
                        tris.Add(next);
                        tris.Add(current + 1);

                        tris.Add(current + 1);
                        tris.Add(next);
                        tris.Add(next + 1);
                    }
                }
            }

            /*
            Debug.Log("vertLen: " + verts.Count + " triLen: " + tris.Count);
            Debug.Log("VerticesLength: " + vertices.Length + " TrianglesLength: " + triangles.Length);

            vertices.Concat(verts).ToArray();
            triangles.Concat(tris).ToArray();

            Debug.Log("VerticesLengthAFTER: " + vertices.Length + " TrianglesLengthAFTER: " + triangles.Length);
            */

            //Debug.Log("vertLen: " + verts.Count + " triLen: " + tris.Count);
            //Debug.Log("VerticesLength: " + vertices.Length + " TrianglesLength: " + triangles.Length);

            int originalVertsLength = vertices.Length;
            Array.Resize(ref vertices, originalVertsLength + verts.Count);
            verts.CopyTo(vertices, originalVertsLength);

            int originalTrianglesLength = triangles.Length;
            Array.Resize(ref triangles, originalTrianglesLength + tris.Count);
            tris.CopyTo(triangles, originalTrianglesLength);

            //Debug.Log("VerticesLengthAFTER: " + vertices.Length + " TrianglesLengthAFTER: " + triangles.Length);
        }

        // Create Mesh with NO extra channels (No Normals, UVs, or Tangents)
        Mesh mesh = new Mesh();
        
        // Optimize for non-reading if generated at runtime
        mesh.SetVertices(vertices);
        mesh.SetTriangles(triangles, 0);

        return mesh;
    }

    [Serializable]
    public class PieceData
    {
        public Mesh mesh;
        public META meta;

        [SerializeReference]
        [ListDrawerSettings(ShowIndexLabels = true, ListElementLabelName = "GetConnectionName")]
        public List<BaseConnection> connections = new List<BaseConnection>();

        
        [SerializeReference]
        [ListDrawerSettings(ShowIndexLabels = true, ListElementLabelName = "GetCollisionName")]
        public List<CollisionShape> collisionShapes = new List<CollisionShape>();
        public Mesh collisionMesh;

        public Texture2D thumbnail;

        public Vector3 max;
        public Vector3 min;
    }

    [MessagePackObject]
    [Union(0, typeof(SphereCollisionShape))]
    [Union(1, typeof(BoxCollisionShape))]
    public abstract class CollisionShape
    {
        [Key(0)] public Vector3 a;
        [Key(1)] public Vector3 t;
        [Key(2)] public float angle;

        public virtual string GetCollisionName() { return this.GetType().Name; }
    }

    [MessagePackObject]
    public class SphereCollisionShape : CollisionShape
    {
        [Key(3)] public float radius;
        public override string GetCollisionName() { return $"Sphere"; }
    }

    [MessagePackObject]
    public class BoxCollisionShape : CollisionShape
    {
        [Key(3)] public Vector3 scale;
        public override string GetCollisionName() { return $"Box"; }
    }

    [Serializable]
    public class META
    {
        // Possible Attributes = aliases, designname, maingroupid, maingroupname, platformid, platformname, version, length, holes
        public string aliases = "NULL";
        public string designname = "NULL";
        public string maingroupid = "NULL";
        public string maingroupname = "NULL";
        public string platformid = "NULL";
        public string platformname = "NULL";
        public string version = "NULL";
        public string length = "NULL";
        public string holes = "NULL";
    }
}
