using FluentValidation;
using JARVIS.Application.Helpers;
using JARVIS.Application.UseCases.Inventory.Behaviours;
using JARVIS.Domain.Entities;
using JARVIS.Domain.Ports;
using JARVIS.Shared.Enums;
using JARVIS.Shared.Requests;
using JARVIS.Shared.Requests.Network;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace JARVIS.Application.UseCases.Inventory.Strategies
{
    /// <summary>
    /// AddingVlanAssetStrategy
    /// </summary>
    public class SavingVlanAssetStrategy : ISaveAssetBehaviour
    {
        private readonly IValidator<CreateVlanRequest> _validator;

        public SavingVlanAssetStrategy(IValidator<CreateVlanRequest> validator)
        {
            _validator = validator;
        }


        /// <summary>
        /// ExecuteAsync
        /// </summary>
        /// <param name="request"></param>
        /// <param name="unitOfWork"></param>
        /// <returns></returns>
        /// <exception cref="ValidationException"></exception>
        public async Task SaveAsset(SaveAssetRequest request, IUnitOfWork unitOfWork)
        {
            switch (request.CommandType)
            {
                case CommandTypeEnum.Create:
                    await unitOfWork.NetworkRepository.VlanInsertAsync(await BuildEntityToSave(request));
                    break;
                case CommandTypeEnum.Update:
                    await unitOfWork.NetworkRepository.VlanUpdateAsync(await BuildEntityToSave(request));
                    break;
                case CommandTypeEnum.Delete:
                    await unitOfWork.NetworkRepository.VlanDeleteAsync(request.AssetId);
                    break;
            }
        }

        /// <summary>
        /// BuildEntityToSave
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private async Task<Vlan> BuildEntityToSave(SaveAssetRequest request)
        {
            //Se deserializa
            var assetToSave = JsonSerializer.Deserialize<CreateVlanRequest>(JsonSerializer.Serialize(request.Asset)) ?? new();

            //Se valida datos
            await new AssetValidation<CreateVlanRequest>().Execute(_validator, assetToSave);

            //Se asignan datos
            return new Vlan
            {
                AssetId = request.AssetId,
                VlanName = assetToSave.Title,
                IpScope = assetToSave.IpScope,
                AreaId = assetToSave.AreaId,
                FixedRange = assetToSave.FixedRange,
                DynamicRange = assetToSave.DynamicRange,
                Mask = assetToSave.SubnetMask,
                Gateway = assetToSave.Gateway,
                DeletedAt = assetToSave?.DeletedAt,
                CreatedAt = request.CreatedAt,
            };
        }
    }
}
