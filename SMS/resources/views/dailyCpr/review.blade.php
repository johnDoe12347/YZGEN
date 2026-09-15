@extends('layouts.app')
@section('content')
<div class="container-fluid">
    <div class="row justify-content-start">
        @include('layouts.left-menu')
        <div class="col-xs-12 col-sm-12 col-md-12 col-lg-10 col-xl-10 col-xxl-10">
            <div class="row pt-2 " style="font-size: 14px"></div>
            <div class="col mt-3">
                @php $isStillComfirm = 1; @endphp
                <h4 class="fw-bold">@lang('localizationkeys.Daily5CRecords')</h4>
                <div class="mb-2 mt-2 bg-white-10 p-4" style="border-radius: 10px">
                    <form method="GET" action="{{ route('daily-cpr.review') }}" class="row g-2 mb-3 align-items-end">
                        <div class="col-lg-3 col-md-6">
                            <label class="form-label">@lang('localizationkeys.FromDate')</label>
                           <input type="text" name="recorded_date_from" id="recorded_date_from" class="form-control" value="{{ \Carbon\Carbon::createFromFormat('d/m/Y', $recorded_date_from)->format('d/m/Y') }}">

                        </div>
                        <div class="col-lg-3 col-md-6">
                            <label class="form-label">@lang('localizationkeys.ToDate')</label>
                            <input type="text" name="recorded_date_to" id="recorded_date_to" class="form-control" value="{{ \Carbon\Carbon::createFromFormat('d/m/Y', $recorded_date_to)->format('d/m/Y') }}">

                        </div>
                        <div class="col-md-2 col-4">
                            <button type="submit" class="btn btn-outline-primary w-100">@lang('localizationkeys.Search')</button>
                        </div>
                        @if ($isStillComfirm == 1)
                            <div class="col-md-4 col-lg-2 col-8">
                                <button type="button" class="btn btn-outline-primary w-100" onclick="submitDailyCpr()">
                                    @lang('localizationkeys.ConfirmReviews')
                                </button>
                            </div>
                        @endif
                    </form>

                    {{-- Table --}}
                    <div class="bg-white card border shadow-sm p-3 mt-3">
                        <div class="card-body table-responsive">
                            <table class="table" id="dailycpr-list">
                                <thead>
                                    <tr>
                                        <th>#</th>
                                        <th>@lang('localizationkeys.Students')</th>
                                        <th>@lang('localizationkeys.Class')</th>
                                        <th>@lang('localizationkeys.5CsType')</th>
                                        <th>@lang('localizationkeys.Status')</th>
                                        <th>@lang('localizationkeys.Grade')</th>
                                        <th>@lang('localizationkeys.Note')</th>
                                        <th>@lang('localizationkeys.RecordedAt')</th>
                                        <th>@lang('localizationkeys.Teacher')</th>
                                        <th>@lang('localizationkeys.Actions')</th>
                                    </tr>
                                </thead>
                                <tbody>
                                    @forelse ($records as $index => $record)
                                        @php if ($record->status == 'REVIEWED') $isStillComfirm = 0; @endphp
                                        <tr>
                                            <input type="hidden" class="id-value" value="{{ $record?->id }}">
                                            <td>{{ $records->firstItem() + $index }}</td>
                                            <td>{{ $record->student->first_name ?? '-' }}</td>
                                            <td>{{ $record->class->class_name ?? '-' }}</td>
                                            <td>{!! \Mews\Purifier\Facades\Purifier::clean($record->assessmentCriteria->criteria_name ?? '-') !!}</td>
                                            <td>{{ $record->status }}</td>
                                            <td>{{ $record->grade }}</td>
                                            <td>{{ $record->notes ?? '-' }}</td>
                                            <td>{{ \Carbon\Carbon::parse($record->recorded_at)->format('d/m/Y') }}</td>
                                            <td>{{ $record->teacher->first_name ?? '-' }}</td>
                                            <td>
                                                @if($record->status == 'SUBMITTED')
                                                    <form action="{{ route('daily-cpr.confirm-review-byOne', $record->id) }}"
                                                        method="POST" class="d-inline"
                                                        onsubmit="return confirm('Are you sure to confirm review?')">
                                                        @csrf
                                                        <button type="submit" class="btn btn-outline-primary">
                                                            @lang('localizationkeys.Confirm')
                                                        </button>
                                                    </form>
                                                @endif
                                            </td>
                                        </tr>
                                    @empty
                                        <tr>
                                            <td colspan="10" class="text-center">@lang('localizationkeys.NoDataFound')</td>
                                        </tr>
                                    @endforelse
                                </tbody>
                            </table>
                        </div>
                        {{ $records->appends(request()->query())->links() }}
                    </div>
                </div>
            </div>
        </div>
    </div>
</div>
<script>
$(function() {
    // Initialize datepickers on page load
    flatpickr('#recorded_date_from, #recorded_date_to', {
            enableTime: false,
            dateFormat: "d/m/Y",
        });
});

function submitDailyCpr() {
    if (!confirm('Are you sure to confirm CPR records?')) return;

    const table = document.getElementById('dailycpr-list');
    const rows = table.querySelectorAll('tbody tr');
    const records = [];
    rows.forEach(row => {
        const record = row.querySelector('.id-value');
        if (record) records.push(parseInt(record.value));
    });

    fetch("{{ route('daily-cpr.confirm-review') }}", {
        method: "POST",
        headers: {
            'Content-Type': 'application/json',
            'X-CSRF-TOKEN': '{{ csrf_token() }}',
            'Accept': 'application/json'
        },
        body: JSON.stringify({ ids: records })
    })
    .then(response => {
        if (!response.ok) return response.json().then(err => { throw err; });
        return response.json();
    })
    .then(data => {
        alert(data.message || "Daily CPR saved successfully!");
        window.location.href = "{{ route('daily-cpr.review') }}";
    })
    .catch(error => {
        console.error("Error:", error);
        let message = "Something went wrong while saving CPR.";
        if (error?.errors) message = Object.values(error.errors).flat().join('\n');
        alert(message);
    });
}

</script>

@endsection
