using System;
using Studio.Common.IO;
using Zenject;

namespace Studio.Connectivity
{
	// Token: 0x02000003 RID: 3
	public class ConnectivityInstaller : Installer<ConnectivityInstaller>
	{
		// Token: 0x06000003 RID: 3 RVA: 0x000020C0 File Offset: 0x000002C0
		public override void InstallBindings()
		{
			base.Container.Bind<PhysicsFileReaderQueue>().AsSingle();
			base.Container.Bind<ConnectivityDatabase>().AsSingle();
			base.Container.Bind<ColliderDatabase>().AsSingle();
			this.BindReaders();
			this.BindWriters();
			this.BindFactories();
			if (!base.Container.HasBinding<IPhysicsDatabaseSettings>())
			{
				base.Container.BindInterfacesTo<PhysicsDatabaseSettings>().AsSingle().WithArguments<LocalFileSystem>(new LocalFileSystem());
			}
		}

		// Token: 0x06000004 RID: 4 RVA: 0x0000213C File Offset: 0x0000033C
		private void BindReaders()
		{
			base.Container.Bind<PhysicsFileReader>().AsSingle();
			base.Container.Bind<PhysicsFileReaderMap>().AsSingle();
			base.Container.BindInterfacesAndSelfTo<ConnectivityFileReader>().AsSingle();
			base.Container.BindInterfacesAndSelfTo<ColliderFileReader>().AsSingle();
			base.Container.Bind<ConnectivityReaderMap>().AsSingle();
			base.Container.Bind<ConnectivityReader>().To(new Type[]
			{
				typeof(AxleReader),
				typeof(BallReader),
				typeof(FixedReader),
				typeof(HingeReader),
				typeof(HoleReader),
				typeof(RailReader),
				typeof(SliderReader),
				typeof(StudReader)
			}).AsSingle();
			base.Container.Bind<ColliderReaderMap>().AsSingle();
			base.Container.Bind<ColliderBaseReader>().To<ColliderBoxReader>().AsSingle();
		}

		// Token: 0x06000005 RID: 5 RVA: 0x0000224C File Offset: 0x0000044C
		private void BindWriters()
		{
			base.Container.Bind<PhysicsFileWriter>().AsSingle();
			base.Container.Bind<PhysicsWriterMap>().AsSingle();
			base.Container.Bind<IPhysicsWriter>().To(new Type[]
			{
				typeof(AxleBaseWriter),
				typeof(BallBaseWriter),
				typeof(FixedBaseWriter),
				typeof(HingeBaseWriter),
				typeof(HoleBaseWriter),
				typeof(RailBaseWriter),
				typeof(SliderBaseWriter),
				typeof(StudBaseWriter),
				typeof(ColliderBoxWriter)
			}).AsSingle();
			base.Container.BindInterfacesAndSelfTo<ConnectivityFileWriter>().AsSingle();
			base.Container.BindInterfacesAndSelfTo<ColliderFileWriter>().AsSingle();
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002330 File Offset: 0x00000530
		private void BindFactories()
		{
			base.Container.BindIFactory<Axle>().FromFactory<AxleFactory>();
			base.Container.BindIFactory<Ball>().FromFactory<BallFactory>();
			base.Container.BindIFactory<Fixed>().FromFactory<FixedFactory>();
			base.Container.BindIFactory<Hinge>().FromFactory<HingeFactory>();
			base.Container.BindIFactory<Hole>().FromFactory<HoleFactory>();
			base.Container.BindIFactory<Rail>().FromFactory<RailFactory>();
			base.Container.BindIFactory<Slider>().FromFactory<SliderFactory>();
			base.Container.BindIFactory<Stud>().FromFactory<StudFactory>();
			base.Container.BindIFactory<ColliderBox>().FromFactory<ColliderBoxFactory>();
			base.Container.BindIFactory<ColliderFile>().FromFactory<ColliderFileFactory>();
			base.Container.BindIFactory<ConnectivityFile>().FromFactory<ConnectivityFileFactory>();
		}
	}
}
