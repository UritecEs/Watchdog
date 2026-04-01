using System;
using System.Threading;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Utilities;

namespace Utilities.Tests
{
    [TestClass]
    public class AsyncWorkerTests
    {
        private static readonly TimeSpan StateTimeout = TimeSpan.FromSeconds(3);

        /// <summary>
        /// Waits up to <see cref="StateTimeout"/> for the worker to reach the expected state.
        /// </summary>
        private static bool WaitForState(AsyncWorker worker, AsyncWorker.State expected)
        {
            var deadline = DateTime.UtcNow + StateTimeout;
            while (DateTime.UtcNow < deadline)
            {
                if (worker.WorkerState == expected) return true;
                Thread.Sleep(10);
            }
            return worker.WorkerState == expected;
        }

        // ---------- Start ----------

        [TestMethod]
        public void Start_FromStopped_TransitionsToRunning()
        {
            var worker = new AsyncWorker(() => false);
            worker.Start();

            Assert.IsTrue(WaitForState(worker, AsyncWorker.State.Running));

            worker.Stop();
        }

        [TestMethod]
        public void Start_SetsIsRunningTrue()
        {
            var worker = new AsyncWorker(() => false);
            worker.Start();

            Assert.IsTrue(WaitForState(worker, AsyncWorker.State.Running));
            Assert.IsTrue(worker.IsRunning);

            worker.Stop();
        }

        [TestMethod]
        public void Start_WhenAlreadyRunning_DoesNotThrow()
        {
            var worker = new AsyncWorker(() => false);
            worker.Start();
            Assert.IsTrue(WaitForState(worker, AsyncWorker.State.Running));

            // Second Start should be a no-op, not an exception
            worker.Start();

            Assert.IsTrue(worker.IsRunning);
            worker.Stop();
        }

        // ---------- Stop ----------

        [TestMethod]
        public void Stop_FromRunning_TransitionsToStopped()
        {
            var worker = new AsyncWorker(() => false);
            worker.Start();
            Assert.IsTrue(WaitForState(worker, AsyncWorker.State.Running));

            worker.Stop();

            Assert.AreEqual(AsyncWorker.State.Stopped, worker.WorkerState);
        }

        [TestMethod]
        public void Stop_WhenAlreadyStopped_DoesNotThrow()
        {
            var worker = new AsyncWorker(() => false);

            // Stop without ever starting should be a no-op
            worker.Stop();

            Assert.AreEqual(AsyncWorker.State.Stopped, worker.WorkerState);
        }

        // ---------- Suspend ----------

        [TestMethod]
        public void Suspend_FromRunning_TransitionsToSuspended()
        {
            var worker = new AsyncWorker(() => false);
            worker.Start();
            Assert.IsTrue(WaitForState(worker, AsyncWorker.State.Running));

            worker.Suspend();

            Assert.IsTrue(WaitForState(worker, AsyncWorker.State.Suspended));
            Assert.IsTrue(worker.IsSuspended);

            worker.Stop();
        }

        [TestMethod]
        public void Suspend_WhenAlreadySuspended_DoesNotThrow()
        {
            var worker = new AsyncWorker(() => false);
            worker.Start();
            Assert.IsTrue(WaitForState(worker, AsyncWorker.State.Running));
            worker.Suspend();
            Assert.IsTrue(WaitForState(worker, AsyncWorker.State.Suspended));

            // Second Suspend should be a no-op
            worker.Suspend();

            Assert.IsTrue(worker.IsSuspended);
            worker.Stop();
        }

        // ---------- Resume ----------

        [TestMethod]
        public void Resume_FromSuspended_TransitionsToRunning()
        {
            var worker = new AsyncWorker(() => false);
            worker.Start();
            Assert.IsTrue(WaitForState(worker, AsyncWorker.State.Running));
            worker.Suspend();
            Assert.IsTrue(WaitForState(worker, AsyncWorker.State.Suspended));

            worker.Resume();

            Assert.IsTrue(WaitForState(worker, AsyncWorker.State.Running));
            Assert.IsTrue(worker.IsRunning);

            worker.Stop();
        }

        // ---------- Full lifecycle ----------

        [TestMethod]
        public void FullLifecycle_Start_Suspend_Resume_Stop()
        {
            var worker = new AsyncWorker(() => false);

            worker.Start();
            Assert.IsTrue(WaitForState(worker, AsyncWorker.State.Running), "Expected Running after Start");

            worker.Suspend();
            Assert.IsTrue(WaitForState(worker, AsyncWorker.State.Suspended), "Expected Suspended after Suspend");

            worker.Resume();
            Assert.IsTrue(WaitForState(worker, AsyncWorker.State.Running), "Expected Running after Resume");

            worker.Stop();
            Assert.AreEqual(AsyncWorker.State.Stopped, worker.WorkerState, "Expected Stopped after Stop");
        }

        [TestMethod]
        public void WorkerJob_IsInvokedWhileRunning()
        {
            int callCount = 0;
            // Return false so the worker waits after each call
            bool Job()
            {
                Interlocked.Increment(ref callCount);
                return false;
            }

            var worker = new AsyncWorker(Job);
            worker.Start();
            Assert.IsTrue(WaitForState(worker, AsyncWorker.State.Running));

            // Signal a few extra executions
            worker.Signal();
            worker.Signal();
            Thread.Sleep(50);

            worker.Stop();

            Assert.IsGreaterThanOrEqualTo(1, callCount, "Job should have been invoked at least once.");
        }
    }
}
