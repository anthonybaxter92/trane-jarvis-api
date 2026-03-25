using FluentValidation;
using JARVIS.Application.Helpers;
using JARVIS.Application.UseCases.Inventory.Behaviours;
using JARVIS.Domain.Entities;
using JARVIS.Domain.Ports;
using JARVIS.Shared.Enums;
using JARVIS.Shared.Requests;
using System.Text.Json;


namespace JARVIS.Application.UseCases.Inventory.Strategies
{
    /// <summary>
    /// AddingPadLockAssetStrategy
    /// </summary>
    public class SavingPadLockAssetStrategy(IValidator<CreatePadLockRequest> validator) : ISaveAssetBehaviour
    {
        /// <summary>
        /// _validator
        /// </summary>
        private readonly IValidator<CreatePadLockRequest> _validator = validator;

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

                    await unitOfWork.NetworkRepository.PadLockInsertAsync(await BuildEntityToSave(request));
                    break;
                case CommandTypeEnum.Update:
                    await unitOfWork.NetworkRepository.PadLockUpdateAsync(await BuildEntityToSave(request));
                    break;
                case CommandTypeEnum.Delete:
                    await unitOfWork.NetworkRepository.PadLockDeleteAsync(request.AssetId);
                    break;
            }
        }

        /// <summary>
        /// BuildEntityToSave
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private async Task<PadLock> BuildEntityToSave(SaveAssetRequest request)
        {
            //Se deserializa
            var assetToSave = JsonSerializer.Deserialize<CreatePadLockRequest>(JsonSerializer.Serialize(request.Asset)) ?? new();

            //Se valida datos
            await new AssetValidation<CreatePadLockRequest>().Execute(_validator, assetToSave);

            //Se asignan datos
            return new PadLock
            {
                PadLockName = assetToSave.PadLockName,
                Code1 = assetToSave.Code1,
                Code2 = assetToSave.Code2,
                Code3 = assetToSave.Code3,
                IdfName = assetToSave.IdfName,
                AssetId = request.AssetId,
                CreatedAt = request.CreatedAt
            };
        }
    }
}
