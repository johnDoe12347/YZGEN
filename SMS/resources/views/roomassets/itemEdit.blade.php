@extends('layouts.app')
@section('content')
    <div class="">
        @include('layouts.left-menu')
        <p class="mb-2 fw-bold" style="font-size: 20px">@lang('localizationkeys.EditRoomAssetItem')</p>
        @include('session-messages')
        <form action="{{ route('roomassets.itemUpdate', $item->id) }}" method="POST">
            @csrf
            @method('PUT')
            {{-- Hidden Room Asset Header ID --}}
            <input type="hidden" name="room_asset_header_id" value="{{ $item->room_asset_header_id }}">
            {{-- Asset --}}
            <div class="mb-3">
                <label class="form-label">@lang('localizationkeys.Assets') <span class="text-danger">*</span></label>
                <select name="asset_id" class="form-select" required>
                    <option value="" disabled>@lang('localizationkeys.Select')</option>
                    @foreach($assets as $asset)
                        <option value="{{ $asset->id }}" {{ $item->asset_id == $asset->id ? 'selected' : '' }}>
                            {{ $asset->asset_name }}
                        </option>
                    @endforeach
                </select>
            </div>

            {{-- Type (auto from selected asset, shown only) --}}
            <div class="mb-3">
                <label class="form-label">Asset Type</label>
                <input type="text" class="form-control" value="{{ $item->asset->asset_type ?? 'N/A' }}" readonly>
            </div>

            {{-- Count --}}
            <div class="mb-3">
                <label class="form-label">Count <span class="text-danger">*</span></label>
                <input type="number" name="number_of_count" class="form-control" required
                    value="{{ $item->number_of_count }}">
            </div>

            {{-- Cost --}}
            <div class="mb-3">
                <label class="form-label">Cost <span class="text-danger">*</span></label>
                <input type="number" name="asset_cost" class="form-control" required value="{{ $item->asset_cost }}">
            </div>

            {{-- Purchased Date --}}
            <div class="mb-3">
                <label class="form-label">Purchased Date <span class="text-danger">*</span></label>
                <input type="text" name="purchased_date" class="form-control" id="purchased_date" autocomplete="off" required value="{{ $item->purchased_date }}">
            </div>

            {{-- Status --}}
            <div class="mb-3">
                <label class="form-label">Status <span class="text-danger">*</span></label>
                <select name="asset_status" class="form-select" required>
                    <option value="New" {{ $item->asset_status == 'New' ? 'selected' : '' }}>New</option>
                    <option value="Used" {{ $item->asset_status == 'Used' ? 'selected' : '' }}>Used</option>
                </select>
            </div>

            {{-- Remarks --}}
            <div class="mb-4">
                <label class="form-label">Remarks</label>
                <textarea name="remarks" class="form-control" rows="3">{{ $item->remarks }}</textarea>
            </div>

            {{-- Buttons --}}
            <div class="d-flex justify-content-between">
                <a href="{{ route('roomassets.show', $item->room_asset_header_id) }}" class="btn btn-secondary">Back</a>
                <button type="submit" class="btn btn-success">Update Items</button>
            </div>
        </form>
    </div>

    <script>
          $('#purchased_date').datepicker({
                format: 'dd/mm/yyyy',
                autoclose: true,
                todayHighlight: true
            });
    </script>
@endsection