@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row">
            @include('layouts.left-menu')
            <div class="col">
                @include('session-messages')

                <div class="card shadow-sm">
                    <div class="card-header bg-seconary text-black">
                        <p class="fw-bold" style="font-size: 20px">@lang('localizationkeys.EditAsset')</p>
                    </div>
                    <div class="card-body">
                        <form action="{{ route('roomassets.update', $roomAssetHeader->id) }}" method="POST">
                            @csrf
                            @method('PUT')

                            {{-- Header Name --}}
                            <div class="mb-3">
                                <label class="form-label">@lang('localizationkeys.AssetCode') <span
                                        class="text-danger">*</span></label>
                                <input type="text" name="asset_header_name" class="form-control"
                                    value="{{ old('asset_header_name', $roomAssetHeader->asset_header_name) }}" required>
                            </div>

                            {{-- Class --}}
                            <div class="mb-3">
                                <label class="form-label">@lang('localizationkeys.AssignToClass') </label>
                                <select name="class_id" id="inputAssignToClass" class="form-select" required>
                                    <option disabled selected>@lang('localizationkeys.ClassPlaceholder')</option>
                                    @foreach ($school_classes as $school_class)
                                        <option value="{{ $school_class->id }}" {{ $roomAssetHeader->class_id == $school_class->id ? 'selected' : '' }}>
                                            {{ $school_class->class_name }}
                                        </option>
                                    @endforeach
                                </select>
                            </div>

                            {{-- Section --}}
                            <div class="mb-3">
                                <label class="form-label">@lang('localizationkeys.AssignToSection') </label>
                                <select name="section_id" id="inputAssignToSection" class="form-select" required>
                                    <option disabled selected>@lang('localizationkeys.SectionPlaceholder')</option>
                                    {{-- Section will be populated dynamically via JS --}}
                                </select>
                            </div>

                            {{-- Remarks --}}
                            <div class="mb-4">
                                <label class="form-label">@lang('localizationkeys.Remarks')</label>
                                <textarea name="remarks" class="form-control"
                                    rows="3">{{ old('remarks', $roomAssetHeader->remarks) }}</textarea>
                            </div>

                            {{-- Asset Items --}}
                            <div class="mb-4">
                                <label class="form-label fw-bold">@lang('localizationkeys.AssetItems')</label>
                                <div class="table-responsive">
                                    <table class="table table-bordered text-center" id="itemsTable">
                                        <thead class="table-light">
                                            <tr>
                                                <th>@lang('localizationkeys.Assets')</th>
                                                <th>@lang('localizationkeys.Type')</th>
                                                <th>@lang('localizationkeys.Count')</th>
                                                <th>@lang('localizationkeys.Cost')</th>
                                                <th>@lang('localizationkeys.PurchaseDate')</th>
                                                <th>@lang('localizationkeys.Status')</th>
                                                <th>@lang('localizationkeys.Remarks')</th>
                                                <th>@lang('localizationkeys.Actions')</th>
                                            </tr>
                                        </thead>
                                        <tbody id="itemsTableBody">
                                            @foreach ($roomAssetHeader->items as $index => $item)
                                                <tr>
                                                    <td>
                                                        <select name="items[{{ $index }}][asset_id]"
                                                            class="form-select asset-select" data-index="{{ $index }}" required>
                                                            <option disabled selected>@lang('localizationkeys.Select')</option>
                                                            @foreach ($assets as $asset)
                                                                <option value="{{ $asset->id }}" {{ $item->asset_id == $asset->id ? 'selected' : '' }}>
                                                                    {{ $asset->asset_name }}
                                                                </option>
                                                            @endforeach
                                                        </select>
                                                    </td>
                                                    <td>
                                                        <input type="text" name="items[{{ $index }}][asset_type]"
                                                            class="form-control asset-type"
                                                            value="{{ $item->asset->asset_type ?? '' }}" readonly>
                                                    </td>
                                                    <td><input type="number" class="form-control"
                                                            name="items[{{ $index }}][number_of_count]"
                                                            value="{{ $item->number_of_count }}" required></td>
                                                    <td><input type="number" class="form-control"
                                                            name="items[{{ $index }}][asset_cost]"
                                                            value="{{ $item->asset_cost }}" required></td>
                                                    <td><input type="date" class="form-control"
                                                            name="items[{{ $index }}][purchased_date]"
                                                            value="{{ \Carbon\Carbon::parse($item->purchased_date)->format('Y-m-d') }}"
                                                            required></td>
                                                    <td>
                                                        <select name="items[{{ $index }}][asset_status]" class="form-select"
                                                            required>
                                                            <option disabled selected>@lang('localizationkeys.Status')</option>
                                                            <option value="New" {{ $item->asset_status == 'New' ? 'selected' : '' }}>@lang('localizationkeys.New')</option>
                                                            <option value="Used" {{ $item->asset_status == 'Used' ? 'selected' : '' }}>@lang('localizationkeys.Used')</option>
                                                        </select>
                                                    </td>
                                                    <td><textarea name="items[{{ $index }}][remarks]" class="form-control"
                                                            rows="1">{{ $item->remarks }}</textarea></td>
                                                    <td><button type="button"
                                                            class="btn btn-danger btn-sm deleteRowBtn">@lang('localizationkeys.Delete')</button>
                                                    </td>
                                                </tr>
                                            @endforeach
                                        </tbody>
                                    </table>
                                </div>
                                <div class="d-flex justify-content-between">
                                    <button type="button" class="btn btn-outline-primary mt-2" id="addRowBtn">+
                                        @lang('localizationkeys.AddItem')</button>

                                    <button type="submit"
                                        class="btn btn-outline-primary">@lang('localizationkeys.Update')</button>
                                </div>
                        </form>
                    </div>
                </div>
            </div>

        </div>
    </div>
    </div>

    {{-- JS --}}
    <script>
        const sectionId = "{{ $roomAssetHeader->section_id }}";

        $('#inputAssignToClass').change(function () {
            var classId = $(this).val();
            var url = '{{ route("get.sections.courses.by.classId", "classId") }}'.replace('classId', classId);

            $.ajax({
                url: url,
                type: 'GET',
                dataType: 'json',
                success: function (response) {
                    let sectionSelect = $('#inputAssignToSection');
                    sectionSelect.empty().append('<option disabled selected>Select section</option>');
                    response.sections.forEach(section => {
                        sectionSelect.append(`<option value="${section.id}" ${section.id == sectionId ? 'selected' : ''}>${section.section_name}</option>`);
                    });
                }
            });
        });

        // Trigger it initially for existing data
        $('#inputAssignToClass').trigger('change');

        const assetTypeMap = @json(
            collect($assets)->mapWithKeys(fn($a) => [$a->id => $a->asset_type])
        );

        $(document).on('change', '.asset-select', function () {
            const index = $(this).data('index');
            const assetId = $(this).val();
            $(`input[name="items[${index}][asset_type]"]`).val(assetTypeMap[assetId] || '');
        });

        let itemIndex = {{ count($roomAssetHeader->items) }};
        const assetOptions = `@foreach ($assets as $asset)<option value="{{ $asset->id }}">{{ $asset->asset_name }}</option>@endforeach`;

        $('#addRowBtn').click(function () {
            const row = `
                                        <tr>
                                            <td>
                                                <select name="items[${itemIndex}][asset_id]" class="form-select asset-select" data-index="${itemIndex}" required>
                                                    <option disabled selected>Select</option>
                                                    ${assetOptions}
                                                </select>
                                            </td>
                                            <td>
                                                <input type="text" name="items[${itemIndex}][asset_type]" class="form-control asset-type" readonly>
                                            </td>
                                            <td><input type="number" class="form-control" name="items[${itemIndex}][number_of_count]" required></td>
                                            <td><input type="number" class="form-control" name="items[${itemIndex}][asset_cost]" required></td>
                                            <td><input type="date" class="form-control" name="items[${itemIndex}][purchased_date]" required></td>
                                            <td>
                                                <select name="items[${itemIndex}][asset_status]" class="form-select" required>
                                                    <option disabled selected>Status</option>
                                                    <option value="New">New</option>
                                                    <option value="Used">Used</option>
                                                </select>
                                            </td>
                                            <td><textarea name="items[${itemIndex}][remarks]" class="form-control" rows="1"></textarea></td>
                                            <td><button type="button" class="btn btn-danger btn-sm deleteRowBtn">🗑</button></td>
                                        </tr>
                                    `;
            $('#itemsTableBody').append(row);
            itemIndex++;
        });

        $(document).on('click', '.deleteRowBtn', function () {
            $(this).closest('tr').remove();
        });
    </script>
@endsection