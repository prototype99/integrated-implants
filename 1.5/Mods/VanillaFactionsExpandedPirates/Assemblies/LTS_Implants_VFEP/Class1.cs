using RimWorld;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using Verse;
using VFEPirates;
using VFECore.Abilities;

namespace LTS_Implants_VFEP
{
    [StaticConstructorOnStartup]
    public class Projectile_GrapplingHook : AbilityProjectile
    {
        public Vector3 Origin
        {
            get
            {
                Vector3 result;
                if (!this.launcher.Spawned)
                {
                    Thing thing = ThingOwnerUtility.SpawnedParentOrMe(this.launcher.ParentHolder);
                    result = ((thing != null) ? thing.DrawPos : this.origin);
                }
                else
                {
                    result = this.launcher.DrawPos;
                }
                return result;
            }
        }

        public override Vector3 ExactPosition
        {
            get
            {
                return (this.ticksTillPull == -1) ? base.ExactPosition : this.destination;
            }
        }

        public void UpdateDest()
        {
            this.destination = this.usedTarget.Cell.ToVector3Shifted();
        }

        public override void Tick()
        {
            base.Tick();
            bool flag = this.ticksTillPull <= 0;
            if (!flag)
            {
                this.ticksTillPull--;
                bool flag2 = this.ticksTillPull <= 0;
                if (flag2)
                {
                    this.Pull();
                }
            }
        }

        public void Pull()
        {
            Log.Warning("0");
            this.ticksTillPull = -2;
            Log.Warning("0.2");
            Pawn pawn = (this.Launcher as Pawn);

            //bool flag = !this.ability.pawn.Dead;
            bool flag = !pawn.Dead;
            Log.Warning("0.3");
            if (flag)
            {
                Log.Warning("0.5");
                IntVec3 intVec = this.usedTarget.Thing.OccupiedRect().AdjacentCells.MinBy((IntVec3 cell) => cell.DistanceTo(this.launcher.Position));
                bool flag2 = Find.Selector.IsSelected(pawn);
                pawn.rotationTracker.FaceTarget(intVec);
                Log.Warning("1");
                //PawnFlyer_Pulled pawnFlyer_Pulled = (PawnFlyer_Pulled)PawnFlyer.MakeFlyer(VFEP_DefOf.VFEP_GrapplingPawn, pawn, intVec, null, null, false, null, null, default(LocalTargetInfo));

                PawnFlyer temp = PawnFlyer.MakeFlyer(VFEP_DefOf.VFEP_GrapplingPawn, pawn, intVec, null, null, false, null, null, default(LocalTargetInfo));

                Log.Warning("1.5");
                //VFEPirates.PawnFlyer_Pulled pawnFlyer_Pulled = (VFEPirates.PawnFlyer_Pulled)temp;
                LTS_Implants_VFEP.PawnFlyer_Pulled pawnFlyer_Pulled = (LTS_Implants_VFEP.PawnFlyer_Pulled)temp;


                Log.Warning("2");
                pawnFlyer_Pulled.Hook = this;


                //pawnFlyer_Pulled.Hook = VFEPirates.Projectile_GrapplingHook.

                Log.Warning("3");
                GenSpawn.Spawn(pawnFlyer_Pulled, intVec, base.Map, WipeMode.Vanish);
                bool flag3 = flag2;
                if (flag3)
                {
                    Find.Selector.Select(pawn, true, true);
                }
            }
            else
            {
                this.Destroy(DestroyMode.Vanish);
            }
        }

        protected override void DrawAt(Vector3 drawLoc, bool flip = false)
        {
            GenDraw.DrawLineBetween(this.Origin, this.DrawPos, AltitudeLayer.PawnRope.AltitudeFor(), Projectile_GrapplingHook.RopeLineMat, 0.05f);
            base.DrawAt(drawLoc, flip);
        }

        protected override void Impact(Thing hitThing, bool blockedByShield = false)
        {
            GenClamor.DoClamor(this, 12f, ClamorDefOf.Impact);
            this.ticksTillPull = 10;
            this.landed = true;
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look<int>(ref this.ticksTillPull, "ticksTillPull", 0, false);
        }

        private static readonly Material RopeLineMat = MaterialPool.MatFrom("UI/Overlays/Rope", ShaderDatabase.Transparent, GenColor.FromBytes(99, 70, 41, 255));

        private int ticksTillPull = -1;
    }



    public class PawnFlyer_Pulled : PawnFlyer
    {
        // Token: 0x06000058 RID: 88 RVA: 0x00003BEC File Offset: 0x00001DEC
        protected override void RespawnPawn()
        {
            base.RespawnPawn();
            this.Hook.Destroy(DestroyMode.Vanish);
        }

        // Token: 0x06000059 RID: 89 RVA: 0x00003C03 File Offset: 0x00001E03
        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_References.Look<Projectile_GrapplingHook>(ref this.Hook, "hook", false);
        }

        // Token: 0x0400001C RID: 28
        public Projectile_GrapplingHook Hook;
    }



    public class PawnFlyerWorker_Pulled : PawnFlyerWorker
    {
        // Token: 0x0600005B RID: 91 RVA: 0x00003C28 File Offset: 0x00001E28
        public PawnFlyerWorker_Pulled(PawnFlyerProperties properties) : base(properties)
        {
        }

        // Token: 0x0600005C RID: 92 RVA: 0x00003C33 File Offset: 0x00001E33
        public override float GetHeight(float t)
        {
            return 0f;
        }
    }
}
