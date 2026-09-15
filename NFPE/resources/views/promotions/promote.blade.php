@extends('layouts.app')

@section('content')
    <div class="container-fluid">
        <div class="row justify-content-start">
            @include('layouts.left-menu')
            <div class="col-lg-10">
                <div class="row pt-3">
                    <div class="col ps-4">
                        <p class="display-6 mb-3 mt-2 fw-bold" style="font-size: 20px">
                            @lang('localizationkeys.PromotionLevels')
                        </p>
                        <div class="card">
                            <div class="card-body table-responsive">
                                <form action="{{ route('promotions.bulkPromote') }}" method="POST" id="promotionForm">
                                    @csrf
                                    {{-- Level select on top --}}
                                    <label for="new_level"
                                        class="fw-bold mb-0">@lang('localizationkeys.SelectLevelToPromote')</label>
                                    <div class=" row mb-3 mt-2 ">
                                        <div class="col-3">
                                            <select name="new_level" id="new_level" class="form-select" required>
                                                <option value="" disabled selected>@lang('localizationkeys.Select')</option>
                                                <option value="Level-1">Level-1</option>
                                                <option value="Level-2">Level-2</option>
                                            </select>
                                        </div>
                                        <div class="d-flex justify-content-end align-items-center col-9">
                                            <button type="submit" class="btn btn-primary ">
                                                @lang('localizationkeys.PromoteSelected')
                                            </button>
                                        </div>
                                    </div>
                                    <table class="table table-bordered">
                                        <thead style="background-color: #dbeafe; text-align: center">
                                            <tr>
                                                <th>
                                                    <input type="checkbox" id="selectAllCheckBox">
                                                </th>
                                                <th>@lang('localizationkeys.No')</th>
                                                <th>@lang('localizationkeys.Name')</th>
                                                <th>@lang('localizationkeys.Level')</th>
                                                <th>@lang('localizationkeys.Gender')</th>
                                                <th>@lang('localizationkeys.Actions')</th>
                                            </tr>
                                        </thead>
                                        <tbody>
                                            @forelse($students as $index => $student)
                                                <tr>
                                                    <td class="text-center">
                                                        <input type="checkbox" name="student_ids[]" value="{{ $student->id }}"
                                                            class="row-checkbox">
                                                    </td>
                                                    <td style="text-align: right">
                                                        {{ \App\Helpers\NumberHelper::formatByLocale(($students->currentPage() - 1) * $students->perPage() + $loop->iteration) }}
                                                    </td>
                                                    <td>{{ $student->student_name }}</td>
                                                    <td>{{ $student->level }}</td>
                                                    <td>{{ $student->gender }}</td>
                                                    <td>
                                                        <a href="{{ route('student.profile', $student->id) }}"
                                                            class="btn btn-sm btn-outline-success">@lang('localizationkeys.Profile')</a>
                                                    </td>
                                                </tr>
                                            @empty
                                                <tr>
                                                    <td colspan="8" class="text-center">
                                                        @lang('localizationkeys.NoStudentsFound')
                                                    </td>
                                                </tr>
                                            @endforelse
                                        </tbody>
                                    </table>
                                </form>
                            </div>
                            {{-- Pagination --}}
                            <div class="d-flex justify-content-between align-items-center ms-3">
                                <p class="fw-bold">
                                    @lang('localizationkeys.Total') {{ $students->total() }}
                                    @lang('localizationkeys.StudentTotal')
                                </p>
                                {{ $students->links() }}
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    {{-- Promotion Confirmation Modal --}}
    <div class="modal fade" id="promotionConfirmModal" tabindex="-1" aria-hidden="true">
        <div class="modal-dialog modal-dialog-centered">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title">@lang('localizationkeys.Confirmation')</h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
                </div>
                <div class="modal-body">
                    @lang('localizationkeys.ConfirmPromotion')
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">
                        @lang('localizationkeys.ConfirmNo')
                    </button>
                    <button type="button" class="btn btn-primary" id="confirmPromotionBtn">
                        @lang('localizationkeys.ConfirmYes')
                    </button>
                </div>
            </div>
        </div>
    </div>

    {{-- Select All Checkbox JS --}}
    <script>
        document.addEventListener('DOMContentLoaded', function () {

            const form = document.getElementById('promotionForm');
            const selectAll = document.getElementById('selectAllCheckBox');
            const checkboxes = document.querySelectorAll('.row-checkbox');
            const newLevel = document.getElementById('new_level');

            let promotionForm = null;

            // Select All
            selectAll.addEventListener('click', function () {
                const allChecked = [...checkboxes].every(cb => cb.checked);
                checkboxes.forEach(cb => cb.checked = !allChecked);
                selectAll.checked = !allChecked;
            });

            // Intercept form submit
            form.addEventListener('submit', function (e) {
                e.preventDefault();

                const selectedStudents = [...checkboxes].filter(cb => cb.checked);

                if (selectedStudents.length === 0) {
                    alert('@lang("localizationkeys.SelectAtLeastOneStudent")');
                    return;
                }

                if (!newLevel.value) {
                    alert('@lang("localizationkeys.SelectLevelFirst")');
                    return;
                }

                promotionForm = form;

                const modal = new bootstrap.Modal(
                    document.getElementById('promotionConfirmModal')
                );
                modal.show();
            });

            // Confirm button inside modal
            document.getElementById('confirmPromotionBtn')
                .addEventListener('click', function () {
                    if (promotionForm) {
                        promotionForm.submit();
                    }
                });

        });
    </script>
@endsection