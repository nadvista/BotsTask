using UnityEngine;

namespace Game.App.Spawn
{
    [RequireComponent(typeof(Agent))]
    [RequireComponent(typeof(LineRenderer))]
    public class AgentPathDrawer : MonoBehaviour
    { 
        private Agent _agent;
        private LineRenderer _lr;
        private Vector3[] _lastCorners;

        private void Awake()
        {
            _agent = GetComponent<Agent>();
            _lr = GetComponent<LineRenderer>();
        }

        private void OnEnable()
        {
            _agent.OnDrawPathStateChanged += OnDrawPathChanged;
            OnDrawPathChanged(_agent.DrawPath);
        }

        private void OnDisable()
        {
            _agent.OnDrawPathStateChanged -= OnDrawPathChanged;
        }

        private void Update()
        {
            if(_agent.DrawPath)
                Draw();
        }

        private void OnDrawPathChanged(bool isEnabled)
        {
            if (!isEnabled)
            {
                _lr.positionCount = 0;
                _lr.enabled = false;
                return;
            }
            else
            {
                _lr.enabled = true;
                Draw();
            }

        }

        private void Draw()
        {
            if (_agent.Navigation.hasPath)
            {
                var corners = _agent.Navigation.path.corners;
                if (corners == _lastCorners)
                    return;
                _lastCorners = corners;

                _lr.positionCount = corners.Length;
                _lr.SetPositions(corners);
            }
            else if (_lastCorners != null)
            {
                _lastCorners = null;
                _lr.positionCount = 0;
            }
        }
    }
}