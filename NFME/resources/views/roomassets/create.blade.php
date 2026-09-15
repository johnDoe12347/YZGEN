@extends('layouts.app')
@section('content')
    <div class="container-fluid">
        <div class="row">
            @include('layouts.left-menu')
            <div class="col mt-3">
                @include('session-messages')

                <div class="card shadow-sm ">
                    <div class="card-header ">
                        <p class="fw-bold" style="font-size: 20px">@lang('localizationkeys.CreateAsset')</p>
                    </div>
                    <div class="card-body">
                        <form action="{{ route('roomassets.store') }}" method="POST">
                            @csrf
                            {{-- Asset Header --}}
                            <div class="mb-3">
                                <label class="form-label">@lang('localizationkeys.AssetCode')<span
                                        class="text-danger">*</span></label>
                                <input type="text" name="asset_header_name" class="form-control"
                                    placeholder="e.g. Science Lab Assets" required value="{{ old('asset_header_name') }}">
                            </div>

                            {{-- Class --}}
                            <div class="mb-3">
                                <label class="form-label">@lang('localizationkeys.AssignToClass')</label>
                                <select name="class_id" id="inputAssignToClass" class="form-select" required>
                                    <option selected disabled>@lang('localizationkeys.ClassPlaceholder')</option>
                                    @foreach ($school_classes as $school_class)
                                        <option value="{{ $school_class->id }}">{{ $school_class->class_name }}</option>
                                    @endforeach
                                </select>
                            </div>

                            {{-- Section --}}
                            <div class="mb-3" hidden>
                                <label class="form-label">@lang('localizationkeys.AssignToSection')<span
                                        class="text-danger">*</span></label>
                                <input type="hidden" name="section_id" value="1">
                                <select name="section_id" id="inputAssignToSection" class="form-select" required>
                                    <option selected disabled>@lang('localizationkeys.SectionPlaceholder')</option>
                                </select>
                            </div>

                            {{-- Remarks --}}
                            <div class="mb-4">
                                <label class="form-label">@lang('localizationkeys.Remarks')</label>
                                <textarea name="remarks" rows="3" class="form-control"
                                    placeholder="Any notes or remarks..."></textarea>
                            </div>

                            {{-- Asset Items Table --}}
                            <div class="mb-4">
                                <label class="form-label fw-bold">@lang('localizationkeys.AssetItems')</label>
                                <div class="table-responsive">
                                    <table class="table table-bordered table-hover align-middle text-center"
                                        id="itemsTable">
                                        <thead class="table-light fw-semibold">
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
                                            <tr>
                                                <td>
                                                    <select name="items[0][asset_id]" class="form-select asset-select"
                                                        data-index="0" required>
                                                        <option value="" disabled selected>@lang('localizationkeys.Select')
                                                        </option>
                                                        @foreach ($assets as $asset)
                                                            <option value="{{ $asset->id }}">{{ $asset->asset_name }}</option>
                                                        @endforeach
                                                    </select>
                                                </td>
                                                <td>
                                                    <input type="text" name="items[0][asset_type]"
                                                        class="form-control asset-type" readonly>
                                                </td>
                                                <td><input type="number" class="form-control"
                                                        name="items[0][number_of_count]" required
                                                        placeholder="count in numbers"></td>
                                                <td><input type="number" class="form-control" name="items[0][asset_cost]"
                                                        required placeholder="cost in numbers"></td>
                                                <td><input type="date" class="form-control" name="items[0][purchased_date]"
                                                        required></td>
                                                <td>
                                                    <select name="items[0][asset_status]" class="form-select" required>
                                                        <option value="" disabled selected>@lang('localizationkeys.Status')
                                                        </option>
                                                        <option value="New">@lang('localizationkeys.New')</option>
                                                        <option value="Used">@lang('localizationkeys.Used')</option>
                                                    </select>
                                                </td>
                                                <td><textarea name="items[0][remarks]" class="form-control" rows="1"
                                                        placeholder="Any notes"></textarea></td>
                                                <td><button type="button"
                                                        class="btn btn-danger btn-sm deleteRowBtn">@lang('localizationkeys.Delete')</button>
                                                </td>
                                            </tr>
                                        </tbody>
                                    </table>
                                </div>
                                <div class="d-flex justify-content-between ">
                                    <button type="button" class="btn btn-outline-primary mt-2 btn" id="addRowBtn">+
                                        @lang('localizationkeys.AddItem')</button>
                                    <button type="submit"
                                        class="btn btn-outline-primary btn mt-2">@lang('localizationkeys.CreateAsset')</button>
                                </div>
                            </div>
                        </form>
                    </div>
                </div>
            </div>
        </div>
    </div>
    {{-- Scripts --}}
    <script>
        // Load Sections Based on Class
        $('#inputAssignToClass').change(function () {
            const classId = $(this).val();
            const url = '{{ route("get.sections.courses.by.classId", "classId") }}'.replace('classId', classId);
            $.ajax({
                url,
                type: 'GET',
                dataType: 'json',
                success: function (response) {
                    const dropdown = $('#inputAssignToSection');
                    dropdown.empty().append('<option disabled selected>Please select a section</option>');
                    response.sections?.forEach(section => {
                        dropdown.append(`<option value="${section.id}">${section.section_name}</option>`);
                    });
                }
            });
        });
        // Asset Type Map
        const assetTypeMap = @json(
            collect($assets)->mapWithKeys(fn($a) => [$a->id => $a->asset_type])
        );

        // Auto-bind asset type
        $(document).on('change', '.asset-select', function () {
            const index = $(this).data('index');
            const assetId = $(this).val();
            $(`input[name="items[${index}][asset_type]"]`).val(assetTypeMap[assetId] || '');
        });
        // Add new row
        let itemIndex = 1;
        const assetOptions = `@foreach ($assets as $asset)<option value="{{ $asset->id }}">{{ $asset->asset_name }}</option>@endforeach`;
        $('#addRowBtn').on('click', function () {
            const row = `
                                                        <tr>
                                                            <td>
                                                                <select name="items[${itemIndex}][asset_id]" class="form-select asset-select" data-index="${itemIndex}" required>
                                                                    <option value="" disabled selected>Select</option>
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
                                                                    <option value="" disabled selected>Status</option>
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
        // Delete row
        $(document).on('click', '.deleteRowBtn', function () {
            $(this).closest('tr').remove();
        });
    </script>
@endsection