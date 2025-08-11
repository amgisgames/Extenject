using System;
using System.Collections;
using NUnit.Framework;
using UnityEngine;
#if EXTENJECT_ADDRESSABLES
using UnityEngine.AddressableAssets;
#endif
using UnityEngine.TestTools;

#if UNITASK_PLUGIN
using Cysharp.Threading.Tasks;
#else
using System.Threading.Tasks;
#endif

namespace Zenject.Tests.IntegrationTests.Async.Addressable
{
    public class TestAddressableFactory : ZenjectIntegrationTestFixture
    {
#if EXTENJECT_ADDRESSABLES
        private AssetReferenceGameObject addressablePrefabReference;
        private IEnumerator ValidateTestDependency()
        {
            yield return AddressableTestUtils.GetAddressableReference("TestAddressablePrefab", r => addressablePrefabReference = r);
        }
#endif

        [TearDown]
        public void Teardown()
        {
            #if EXTENJECT_ADDRESSABLES
            addressablePrefabReference = null;
            #endif
            Resources.UnloadUnusedAssets();
        }

        [UnityTest]
        [Timeout(10000)]
        public IEnumerator FactoryInstantiatePrefabForComponent()
        {
            #if EXTENJECT_ADDRESSABLES
            yield return ValidateTestDependency();
            #endif

            PreInstall();
            #if EXTENJECT_ADDRESSABLES
            Container.BindFactory<int, AddressableTargetComponent, AddressableTargetComponent.Factory>()
                .FromComponentInAssetReference(addressablePrefabReference);
                #endif
            PostInstall();

            yield return null;

            var factory = Container.Resolve<AddressableTargetComponent.Factory>();

            Assert.IsNotNull(factory);
            Assert.IsTrue(factory.IsAsync);

            const int parameterToPass = 2;
            bool success = false;
            ContinueTaskWith(factory.CreateAsync(parameterToPass), result =>
            {
                Assert.IsNotNull(result);
                Assert.AreEqual(parameterToPass, result.InjectedValue);
                success = true;
            });

            for (int frameCounter = 0; frameCounter < 10000; frameCounter++)
            {
                yield return null;
                if (success)
                    Assert.Pass();
            }

            Assert.Fail();
        }

        [UnityTest]
        [Timeout(10000)]
        public IEnumerator FactoryInstantiatePrefab()
        {
            #if EXTENJECT_ADDRESSABLES
            yield return ValidateTestDependency();
            #endif

            PreInstall();
            #if EXTENJECT_ADDRESSABLES
            Container.BindFactory<GameObject, SimpleFactory>()
                .FromAssetReferenceGameObject(addressablePrefabReference);
                #endif
            PostInstall();

            yield return null;

            var factory = Container.Resolve<SimpleFactory>();

            Assert.IsNotNull(factory);
            Assert.IsTrue(factory.IsAsync);

            bool success = false;
            ContinueTaskWith(factory.CreateAsync(), result =>
            {
                Assert.IsNotNull(result);
                success = true;
            });

            for (int frameCounter = 0; frameCounter < 10000; frameCounter++)
            {
                yield return null;
                if (success)
                    Assert.Pass();
            }

            Assert.Fail();
        }

        [UnityTest]
        [Timeout(10000)]
        public IEnumerator FactoryInstantiatePrefabForComponent_Pooled()
        {
            #if EXTENJECT_ADDRESSABLES
            yield return ValidateTestDependency();
            #endif

            PreInstall();
            #if EXTENJECT_ADDRESSABLES
            Container.BindFactory<int, AddressableTargetComponent, AddressableTargetComponent.Factory>()
                .FromMonoPoolableMemoryPoolAsync(x => x
                    .FromComponentInAssetReference(addressablePrefabReference)
                );
                #endif
            PostInstall();

            yield return null;

            var factory = Container.Resolve<AddressableTargetComponent.Factory>();

            Assert.IsNotNull(factory);

            const int parameterToPass = 2;
            bool success = false;
            ContinueTaskWith(factory.CreateAsync(parameterToPass), result =>
            {
                Assert.IsNotNull(result);
                Assert.AreEqual(parameterToPass, result.InjectedValue);
                success = true;
            });

            for (int frameCounter = 0; frameCounter < 10000; frameCounter++)
            {
                yield return null;
                if (success)
                    Assert.Pass();
            }

            Assert.Fail();
        }

#if UNITASK_PLUGIN
        private static async void ContinueTaskWith<T>(UniTask<T> task, Action<T> continuation)
#else
        private static async void ContinueTaskWith<T>(Task<T> task, Action<T> continuation)
#endif
        {
            try
            {
                T result = await task;
                continuation(result);
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }
        }

        public class SimpleFactory : PlaceholderFactory<GameObject>
        {
        }
    }
}