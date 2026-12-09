#region Imports

global using System;
global using System.Collections;
global using System.Collections.Generic;
global using System.Linq;

#endregion

#region Aliases

// Core
// Object
global using UnityGO = UnityEngine.GameObject;
global using UnityMB = UnityEngine.MonoBehaviour;
global using UnitySO = UnityEngine.ScriptableObject;
global using UnityBehaviour = UnityEngine.Behaviour;
global using UnityComponent = UnityEngine.Component;
global using UnityObject = UnityEngine.Object;
global using UnityTransform = UnityEngine.Transform;
// Attributes
global using Serialize = UnityEngine.SerializeField;
global using AssetMenu = UnityEngine.CreateAssetMenuAttribute;
global using ContextMenu = UnityEngine.ContextMenu;
global using Range = UnityEngine.RangeAttribute;
// Math
global using Vector2 = UnityEngine.Vector2;
global using Vector3 = UnityEngine.Vector3;
global using Rect = UnityEngine.Rect;
global using Color = UnityEngine.Color;
global using Quaternion = UnityEngine.Quaternion;
#if UNITY_2017_2_OR_NEWER
global using Vector2Int = UnityEngine.Vector2Int;
global using Vector3Int = UnityEngine.Vector3Int;
global using RectInt = UnityEngine.RectInt;
#endif
// Scene
global using UnitySceneManager = UnityEngine.SceneManagement.SceneManager;
global using UnityScene = UnityEngine.SceneManagement.Scene;
// Graphics
global using Texture2D = UnityEngine.Texture2D;
global using Texture = UnityEngine.Texture;
global using RenderTexture = UnityEngine.RenderTexture;
// Other
global using UnityLayerMask = UnityEngine.LayerMask;
global using UnityExecutionOrder = UnityEngine.DefaultExecutionOrder;
global using UnityDebug = UnityEngine.Debug;
global using UnityRandom = UnityEngine.Random;
global using UnityTime = UnityEngine.Time;
global using UnityAsyncOperation = UnityEngine.AsyncOperation;
global using UnityAwaitable = UnityEngine.Awaitable;

// Physics2D
#if USING_COM_UNITY_MODULES_PHYSICS2D
global using UnityPhysics2D = UnityEngine.Physics2D;
global using UnityCollider2D = UnityEngine.Collider2D;
global using UnityCircleCollider2D = UnityEngine.CircleCollider2D;
global using UnityBoxCollider2D = UnityEngine.BoxCollider2D;
global using UnityCapsuleCollider2D = UnityEngine.CapsuleCollider2D;
global using UnityEdgeCollider2D = UnityEngine.EdgeCollider2D;
global using UnityPolygonCollider2D = UnityEngine.PolygonCollider2D;
global using UnityCompositeCollider2D = UnityEngine.CompositeCollider2D;
global using UnityCustomCollider2D = UnityEngine.CustomCollider2D;
#endif

// Physics
#if USING_COM_UNITY_MODULES_PHYSICS
global using UnityPhysics = UnityEngine.Physics;
global using UnityCollider = UnityEngine.Collider;
global using UnitySphereCollider = UnityEngine.SphereCollider;
global using UnityBoxCollider = UnityEngine.BoxCollider;
global using UnityCapsuleCollider = UnityEngine.CapsuleCollider;
global using UnityMeshCollider = UnityEngine.MeshCollider;
#endif

#endregion